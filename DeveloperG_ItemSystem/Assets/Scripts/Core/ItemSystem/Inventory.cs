using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;
using Newtonsoft.Json;

[JsonConverter(typeof(InventoryConverter))]
public class Inventory : IDisposable
{
    // 인벤토리 크기가 지정되지 않았을 때의 기본 크기.
    private const int kDefaultSize = 4;

    #region Events
    // 인벤토리 크기가 바뀌었을 때 호출되는 이벤트
    public delegate void InventorySizeChangedHandler(Inventory inventory, int currentSize, int prevSize);
    // 인벤토리에 보관된 커런시의 최대 수량이 바뀌었을 때 호출되는 이벤트
    public delegate void CurrencyMaxAmountChangedHandler(Inventory inventory, Currency currency, int currentMaxAmount, int prevMaxAmount);
    // 인벤토리에 보관된 커런시의 수량가 바뀌었을 때 호출되는 이벤트
    public delegate void CurrencyAmountChangedHandler(Inventory inventory, Currency currency, int currentAmount, int prevAmount);
    // 인벤토리에 보관된 아이템의 스택이 바뀌었을 때 호출되는 이벤트
    public delegate void ItemStackChangedHandler(Inventory inventory, int slotIndex, Item item, int currentStack, int prevStack);
    // 인벤토리의 슬롯에 아이템이 설정되었을 때 호출되는 이벤트
    public delegate void SetSlotHandler(Inventory inventory, int slotIndex, Item item);
    // 인벤토리가 비워졌을 때(Clear) 호출되는 이벤트
    public delegate void ClearedHandler(Inventory inventory);
    // 인벤토리가 정렬되었을 때 호출되는 이벤트
    public delegate void SortedHandler(Inventory inventory);
    #endregion

    private object owner;

    private List<Currency> currencies = new();

    // 아이템을 저장하는 실제 배열. 빈 슬롯은 null.
    private Item[] slots;
    // 비어있는 슬롯의 인덱스만 모아놓은 집합.
    // 새 아이템을 추가할 빈 공간을 빠르게 찾기 위함.
    private SortedSet<int> emptySlots;
    // 아이템이 들어있는 슬롯의 {인덱스: 아이템} 쌍.
    // 아이템이 있는 슬롯만 순회할 때 이용
    private SortedDictionary<int, Item> itemsBySlot;

    public object Owner
    {
        get => owner;
        set
        {
            if (owner == value)
                return;

            owner = value;
            // 소유자가 Entity 타입이라면 인벤토리 내 모든 아이템의 소유자를 새 소유자로 갱신.
            if (owner is Entity ownerEntity)
            {
                foreach (var itemBySlot in itemsBySlot)
                    itemBySlot.Value.Owner = ownerEntity;
            }
        }
    }
    // 인벤토리가 꽉 찼을 때 자동으로 크기를 늘릴지 여부.
    public bool IsUseAutoResize { get; set; }
    public int Size
    {
        get => slots.Length;
        set
        {
            if (value == Size)
                return;

            // 인벤토리 크기를 줄일 경우, 비워지는 슬롯에 아이템이 없는지 확인.
            Debug.Assert(value > Size || slots.TakeLast(Size - value).All(x => x == null),
                $"Invetory::Size({value}) - Slot에 Item이 있으면 Size를 줄일 수 없습니다.");

            int prevSize = Size;
            Array.Resize(ref slots, value);

            // 늘어난 만큼의 인덱스를 빈 슬롯으로 추가.
            if (value > prevSize)
                emptySlots.UnionWith(Enumerable.Range(prevSize, value - prevSize));
            // 줄어든 만큼의 인덱스를 빈 슬롯에서 제거.
            else
            {
                for (int i = prevSize - 1; i >= value; i--)
                    emptySlots.Remove(i);
            }

            onInventorySizeChanged?.Invoke(this, Size, prevSize);
        }
    }
    public IReadOnlyList<Currency> Currencies => currencies;
    public IReadOnlyList<Item> Slots => slots;
    public IDictionary<int, Item> ItemsBySlot => itemsBySlot;
    public bool IsFull => emptySlots.Count == 0;

    public event InventorySizeChangedHandler onInventorySizeChanged;
    public event CurrencyMaxAmountChangedHandler onCurrencyMaxAmountChanged;
    public event CurrencyAmountChangedHandler onCurrencyAmountChanged;
    public event ItemStackChangedHandler onItemStackChanged;
    public event ClearedHandler onCleared;
    public event SortedHandler onSorted;
    public event SetSlotHandler onSetSlot;

    public Inventory(object owner, int size, bool isUseAutoResize = false)
    {
        size = size == 0 ? kDefaultSize : size;

        this.owner = owner;
        slots = new Item[size];
        // 0부터 size-1까지의 모든 인덱스를 빈 슬롯으로 초기화.
        emptySlots = new SortedSet<int>(Enumerable.Range(0, size));
        itemsBySlot = new SortedDictionary<int, Item>();
        IsUseAutoResize = isUseAutoResize;
    }

    public Inventory(object owner, Inventory copy)
        : this(owner, copy.Size, copy.IsUseAutoResize)
    {
        foreach (var currency in copy.currencies)
        {
            SetMaxAmount(currency);
            AddAmount(currency);
        }

        foreach ((int slotIndex, Item item) in copy.ItemsBySlot)
        {
            var clone = item.Clone() as Item;
            SetSlot(slotIndex, clone);
        }
    }

    public Inventory(object owner)
        : this(owner, kDefaultSize, true)
    {
    }

    public Inventory()
    : this(null)
    {
    }

    // 지정된 인덱스에 아이템을 설정하는 함수.
    public void SetSlot(int index, Item item)
    {
        // 인벤토리에는 원본 Item이 아닌, 사본(Clone) Item만 담을 수 있음.
        Debug.Assert(item == null || item.IsClone,
            $"Inventory::SetSlot({index}, {(item == null ? "null" : item.CodeName)}) - Clone인 Item만 담을 수 있습니다.");

        // 슬롯을 비우는 경우
        if (item == null)
        {
            if (slots[index] != null)
                slots[index].onStackChanged -= OnItemStackChanged;

            emptySlots.Add(index);
            itemsBySlot.Remove(index);
        }
        // 슬롯에 새 아이템을 넣는 경우
        else
        {
            // 인벤토리에 처음 들어오는 아이템이라면
            if (!Contains(item))
            {
                item.Owner = Owner as Entity;
                item.onStackChanged += OnItemStackChanged;
            }

            emptySlots.Remove(index);
            itemsBySlot[index] = item;
        }

        slots[index] = item;
        onSetSlot?.Invoke(this, index, item);
    }

    // 인벤토리에 관리할 재화(Currency)를 등록하는 함수.
    private Currency RegisterCurrency(Currency currency)
    {
        Debug.Assert(!currencies.Exists(x => x.ID == currency.ID), $"Inventory::RegisterCurrency({currency.CodeName}) - 이미 존재하는 화폐입니다.");

        var newCurrency = currency.Clone() as Currency;
        newCurrency.onMaxAmountChanged += OnCurrencyMaxAmountChanged;
        newCurrency.onAmountChanged += OnCurrencyAmountChanged;

        currencies.Add(newCurrency);

        return newCurrency;
    }
    private Currency RegisterCurrency(string codeName)
        => RegisterCurrency(IODatabase.StaticSelect<Currency>(codeName));
    private Currency RegisterCurrency(int id)
        => RegisterCurrency(IODatabase.StaticSelect<Currency>(id));

    public Currency GetCurrency(string codeName)
        => currencies.FirstOrDefault(x => x.CodeName == codeName);
    public Currency GetCurrency(int id)
        => currencies.FirstOrDefault(x => x.ID == id);
    public Currency GetCurrency(Currency currency)
        => GetCurrency(currency.ID);

    private void SetMaxAmountDirectly(Currency currency, int maxAmount)
    {
        Debug.Assert(currencies.Contains(currency), $"Inventory::SetMaxCurrencyDirectly - " +
            $"Inventory에 존재하지 않는 currency({currency.CodeName})입니다.");

        currency.MaxAmount = maxAmount;
    }

    private void SetAmountDirectly(Currency currency, int amount)
    {
        Debug.Assert(currencies.Contains(currency), $"Inventory::SetAmountDirectly - " +
            $"Inventory에 존재하지 않는 currency({currency.CodeName})입니다.");

        currency.Amount = amount;
    }

    // 특정 재화의 최대량을 설정. 재화가 없으면 새로 등록 후 설정. (Get or Register 패턴)
    public void SetMaxAmount(int id, int amount)
        => SetMaxAmountDirectly(GetCurrency(id) ?? RegisterCurrency(id), amount);
    public void SetMaxAmount(string codeName, int amount)
        => SetMaxAmountDirectly(GetCurrency(codeName) ?? RegisterCurrency(codeName), amount);
    public void SetMaxAmount(Currency currency, int amount)
        => SetMaxAmount(currency.ID, amount);
    public void SetMaxAmount(Currency currency)
        => SetMaxAmount(currency, currency.MaxAmount);

    // 특정 재화의 현재량을 설정. 재화가 없으면 새로 등록 후 설정. (Get or Register 패턴)
    public void SetAmount(int id, int amount)
        => SetAmountDirectly(GetCurrency(id) ?? RegisterCurrency(id), amount);
    public void SetAmount(string codeName, int amount)
        => SetAmountDirectly(GetCurrency(codeName) ?? RegisterCurrency(codeName), amount);
    public void SetAmount(Currency currency, int amount)
        => SetAmount(currency.ID, amount);
    public void SetAmount(Currency currency)
        => SetAmount(currency, currency.Amount);

    // 특정 재화의 양을 증가/감소. 재화가 없으면 새로 등록 후 처리. (Get or Register 패턴)
    private void AddAmountDirectly(Currency currency, int amount)
    {
        Debug.Assert(currencies.Contains(currency), $"Inventory::AddCurrencyDirectly - " +
            $"Inventory에 존재하지 않는 currency({currency.CodeName})입니다.");

        currency.Amount += amount;
    }

    public void AddAmount(string codeName, int amount)
        => AddAmountDirectly(GetCurrency(codeName) ?? RegisterCurrency(codeName), amount);
    public void AddAmount(int id, int amount)
        => AddAmountDirectly(GetCurrency(id) ?? RegisterCurrency(id), amount);
    public void AddAmount(Currency currency, int amount)
        => AddAmount(currency.ID, amount);
    public void AddAmount(Currency currency)
        => AddAmount(currency, currency.Amount);
    public void AddAmount(CurrencyContainer currencyContainer)
        => AddAmount(currencyContainer.Item, currencyContainer.Amount);

    // 재화의 최대량/현재량을 가져오는 메서드들.
    public int GetMaxAmount(string codeName)
        => GetCurrency(codeName)?.MaxAmount ?? RegisterCurrency(codeName).MaxAmount;
    public int GetMaxAmount(int id)
        => GetCurrency(id)?.MaxAmount ?? RegisterCurrency(id).MaxAmount;
    public int GetMaxAmount(Currency currency)
        => GetCurrency(currency)?.MaxAmount ?? RegisterCurrency(currency.ID).MaxAmount;

    public int GetAmount(string codeName)
        => GetCurrency(codeName)?.Amount ?? 0;
    public int GetAmount(int id)
        => GetCurrency(id)?.Amount ?? 0;
    public int GetAmount(Currency currency)
        => GetCurrency(currency)?.Amount ?? 0;

    // 아이템을 수량만큼 추가하거나 제거하는 함수.
    public void AddItem(Item item, int amount)
    {
        if (amount < 0)
            DecreaseItem(item, -amount);
        else if (amount > 0)
            IncreaseItem(item, amount);
    }

    public void AddItem(Item item)
        => AddItem(item, item.IsClone ? item.Stack : 1);

    // 아이템 수량을 감소시키는 로직
    private void DecreaseItem(Item item, int amount)
    {
        int itemLevel = item.IsClone ? item.Level : 1;
        var findedPair = FindLowestStackedItem(item, itemLevel);
        int slotIndex = findedPair.Key;
        var findedItem = findedPair.Value;

        Debug.Assert(findedItem != null, $"Inventory::DecreaseItem({item.CodeName}, {amount}) - 아이템이 존재하지 않습니다.");

        if (findedItem.Stack >= amount)
            findedItem.Stack -= amount;
        else
        {
            amount -= findedItem.Stack;
            findedItem.Stack = 0;

            DecreaseItem(item, amount);
        }
    }

    // 아이템 수량을 증가시키는 복잡한 로직
    private void IncreaseItem(Item item, int amount)
    {
        Debug.Assert(amount > 0, $"Inventory::IncreaseItem({item.CodeName}, {amount}) - amount는 0보다 커야합니다.");
        Debug.Assert(!IsFull || IsUseAutoResize, $"Inventory::IncreaseItem({item.CodeName}, {amount}) - 빈 슬롯이 존재하지 않습니다.");

        int level = item.IsClone ? item.Level : 1;
        // 1. 인벤토리에 있는 같은 아이템 중 여유 공간이 있는 아이템이 있는지 찾음.
        var findedItem = item.MaxStack > 1 ?
            itemsBySlot.FirstOrDefault(x => x.Value.ID == item.ID && x.Value.Level == level && !x.Value.IsFullyStacked).Value : null;

        // 2. 인벤토리에 여유 공간이 있는 아이템이 없다면, 새 슬롯에 아이템을 생성함.
        if (findedItem == null)
        {
            findedItem = item.Clone() as Item;
            // 새 슬롯에 채울 양 계산.
            // amount가 아이템의 최대 스택보다 크다면 함수를 재귀 호출하여 나눠서 작업할 것임
            int stack = amount > item.MaxStack ? item.MaxStack : amount;
            amount -= stack;

            // 인자로 넘어온 아이템이 사본 아이템일 경우
            if (item.IsClone)
            {
                findedItem.Owner = Owner as Entity;
                findedItem.Stack = stack;
            }
            // 인자로 넘어온 아이템이 원본 아이템일 경우
            else
                findedItem.Setup(Owner as Entity, level, stack);

            // 3. 빈 슬롯이 없는데 자동 리사이즈가 켜져 있으면 인벤토리 크기를 늘림.
            if (emptySlots.Count == 0)
                Size = Size == 0 ? kDefaultSize : Size * 2;

            // 가장 앞 번호의 빈 슬롯을 가져와 아이템을 배치.
            // 이러면 아이템이 앞에서부터 순서대로 채워짐
            var emptySlotIndex = emptySlots.Min;
            SetSlot(emptySlotIndex, findedItem);
        }
        // 4. 인벤토리에 있는 아이템에 여유 공간(Stack)이 있으면
        else
        {
            int freeStackSize = findedItem.FreeStackSize;
            int additionalStack = amount > freeStackSize ? freeStackSize : amount;

            // 스택을 채움.
            findedItem.Stack += additionalStack;
            amount -= additionalStack;
        }

        // 5. 아직 추가해야 할 아이템이 남아있으면, 재귀 호출로 나머지 과정을 반복
        if (amount > 0)
            IncreaseItem(item, amount);
    }

    // 아이템을 인벤토리에 저장하고, 인자로 들어온 아이템을 파괴하는 함수
    // (예: 필드에 떨어진 아이템을 주웠을 때)
    public void Store(Item item)
    {
        AddItem(item);
        if (item.IsClone)
            UnityEngine.Object.Destroy(item);
    }

    public void Store(ItemSelector itemSelector)
    {
        var item = itemSelector.Create();
        Store(item);
    }

    // 인벤토리에서 아이템을 지정된 수량만큼 꺼내어 사본을 반환하는 함수
    public Item PopItem(Item item, int amount = 1)
    {
        // 아이템은 한번에 아이템의 최대 수량까지만 꺼낼 수 있음
        Debug.Assert(amount > 0 && amount <= item.MaxStack, $"Inventory::Pop({item.CodeName}, {amount}) - amount는 0 초과, {item.MaxStack} 이하여야 합니다.");

        var clone = FindLowestStackedItem(item).Value.Clone() as Item;
        clone.Stack = amount;
        AddItem(item, -amount);

        return clone;
    }

    // 인벤토리에 아이템을 넣을 수 있는 여유 공간이 얼마나 남아있는지 가져오는 함수.
    public int GetTotalFreeStackSize(Item item)
    {
        // 자동 리사이즈가 켜져 있으면 무한대.
        if (IsUseAutoResize)
            return int.MaxValue;

        int totalFreeStackSize = 0;
        int itemLevel = item.IsClone ? item.Level : 1;

        // 1. 인벤토리에 있는 같은 종류 아이템들의 남은 여유 공간을 모두 더함.
        foreach ((_, Item slotItem) in itemsBySlot)
        {
            if (slotItem.ID == item.ID && slotItem.Level == itemLevel)
                totalFreeStackSize += slotItem.FreeStackSize;
        }

        // 2. 비어있는 슬롯에 넣을 수 있는 아이템의 수를 모두 더함.
        totalFreeStackSize += emptySlots.Count * item.MaxStack;

        return totalFreeStackSize;
    }

    // 지정된 슬롯의 아이템을 인벤토리에서 '제거'하는 함수
    // 아이템을 파괴하지는 않음.
    public void RemoveItemAt(int slotIndex)
    {
        var item = slots[slotIndex];
        if (item == null)
            return;

        if (item.IsEquipped)
            item.Wearer.Unequip(item);

        SetSlot(slotIndex, null);
    }

    public int RemoveItem(Item item)
    {
        if (item == null)
            return -1;

        var findedItem = itemsBySlot.FirstOrDefault(x => x.Value == item);
        if (findedItem.Value != null)
        {
            RemoveItemAt(findedItem.Key);
            return findedItem.Key;
        }
        else
            return -1;
    }

    // 지정된 슬롯의 아이템을 인벤토리에서 제거 후 '파괴'하는 함수
    public void DeleteItemAt(int slotIndex, bool isForce = false)
    {
        var item = slots[slotIndex];
        if (item == null)
            return;

        Debug.Assert(item.IsDeletable || isForce, $"Inventory::DeleteItemAt({slotIndex}, {isForce}) - 삭제할 수 없는 Item입니다.");

        RemoveItemAt(slotIndex);

        UnityEngine.Object.Destroy(item);
    }

    public int DeleteItem(Item item, bool isForce = false)
    {
        if (item == null)
            return -1;

        var findedItem = itemsBySlot.FirstOrDefault(x => x.Value == item);
        if (findedItem.Value != null)
        {
            DeleteItemAt(findedItem.Key);
            return findedItem.Key;
        }
        else
            return -1;
    }

    // 조건에 맞는 아이템과 그 슬롯 인덱스를 찾는 메서드들.
    public KeyValuePair<int, Item> FindItem(Func<Item, bool> predicate)
    {
        var findedItem = itemsBySlot.FirstOrDefault(x => predicate(x.Value));
        if (findedItem.Value == null)
            findedItem = new KeyValuePair<int, Item>(-1, null);

        return findedItem;
    }
    public KeyValuePair<int, Item> FindItem(Item item, int level)
        => FindItem(x => x.ID == item.ID && x.Level == level);
    public KeyValuePair<int, Item> FindItem(Item item)
        => FindItem(item, item.IsClone ? item.Level : 1);
    public KeyValuePair<int, Item> FindItem(string codeName)
        => FindItem(x => x.CodeName == codeName);
    public KeyValuePair<int, Item> FindItem(string codeName, int level)
        => FindItem(x => x.CodeName == codeName && x.Level == level);
    public KeyValuePair<int, Item> FindItem(int id)
        => FindItem(x => x.ID == id);
    public KeyValuePair<int, Item> FindItem(int id, int level)
        => FindItem(x => x.ID == id && x.Level == level);
    public KeyValuePair<int, Item> FindItem(Category category)
        => FindItem(x => x.HasCategory(category));

    // 조건에 맞는 아이템의 총 스택 수량을 계산하는 함수
    public int GetTotalStack(Func<Item, bool> predicate)
    {
        int totalStack = 0;
        foreach (var pair in itemsBySlot)
        {
            var item = pair.Value;
            if (predicate(item))
                totalStack += item.Stack;
        }

        return totalStack;
    }
    public int GetTotalStack(Item item, int level)
        => GetTotalStack(x => x.ID == item.ID && x.Level == level);
    public int GetTotalStack(Item item)
        => GetTotalStack(item.ID, item.IsClone ? item.Level : 1);
    public int GetTotalStack(int id)
        => GetTotalStack(x => x.ID == id);
    public int GetTotalStack(int id, int level)
        => GetTotalStack(x => x.ID == id && x.Level == level);
    public int GetTotalStack(string codeName)
        => GetTotalStack(x => x.CodeName == codeName);
    public int GetTotalStack(string codeName, int level)
        => GetTotalStack(x => x.CodeName == codeName && x.Level == level);

    // 조건에 맞는 아이템의 존재 여부 확인하는 함수
    public bool HasItem(Func<Item, bool> predicate)
        => itemsBySlot.Any(x => predicate(x.Value));
    public bool HasItem(Item item)
        => HasItem(item, item.IsClone ? item.Level : 1);
    public bool HasItem(Item item, int level)
        => HasItem(x => x.ID == item.ID && x.Level == level);
    public bool HasItem(int id)
        => HasItem(x => x.ID == id);
    public bool HasItem(int id, int level)
        => HasItem(x => x.ID == id && x.Level == level);
    public bool HasItem(string codeName)
        => HasItem(x => x.CodeName == codeName);
    public bool HasItem(string codeName, int level)
        => HasItem(x => x.CodeName == codeName && x.Level == level);

    // 조건에 맞는 아이템의 슬롯 인덱스를 반환하는 함수
    public int FindIndex(Func<Item, bool> predicate)
    {
        var pair = itemsBySlot.FirstOrDefault(x => predicate(x.Value));
        return pair.Value == null ? -1 : pair.Key;
    }
    public int FindIndex(Item item)
        => FindIndex(x => x == item);

    // 인벤토리에 아이템이 있는 확인하는 함수
    public bool Contains(Item item)
        => itemsBySlot.ContainsValue(item);

    // 조건에 맞는 아이템 중 스택이 가장 적게 쌓인 아이템을 찾음.
    public KeyValuePair<int, Item> FindLowestStackedItem(Func<Item, bool> predicate)
    {
        KeyValuePair<int, Item> findedItem = new KeyValuePair<int, Item>(-1, null);
        int minStack = int.MaxValue;

        foreach (var pair in itemsBySlot)
        {
            var item = pair.Value;
            if (predicate(item) && item.Stack <= minStack)
            {
                findedItem = pair;
                minStack = item.Stack;
            }
        }

        return findedItem;
    }
    
    public KeyValuePair<int, Item> FindLowestStackedItem(Item item, int level)
        => FindLowestStackedItem(x => x.ID == item.ID && x.Level == level);
    public KeyValuePair<int, Item> FindLowestStackedItem(Item item)
        => FindLowestStackedItem(item, item.IsClone ? item.Level : 1);
    public KeyValuePair<int, Item> FindLowestStackedItem(string codeName, int level)
        => FindLowestStackedItem(x => x.CodeName == codeName && x.Level == level);
    public KeyValuePair<int, Item> FindLowestStackedItem(int id, int level)
        => FindLowestStackedItem(x => x.ID == id && x.Level == level);

    public void Sort(Comparison<Item> comparison)
    {
        // 1. 슬롯 배열을 정렬. null인 아이템은 뒤로 보냄.
        Array.Sort(slots, (a, b) =>
        {
            if (a == null)
                return 1;
            else if (b == null)
                return -1;
            else
                return comparison(a, b);
        });

        // 2. 정렬된 배열을 기준으로 emptySlots, itemsBySlot를 재설정.
        emptySlots.Clear();
        itemsBySlot.Clear();

        for (int i = 0; i < Size; i++)
        {
            var slotItem = slots[i];
            if (slotItem != null)
                itemsBySlot[i] = slotItem;
            else
                emptySlots.Add(i);
        }

        onSorted?.Invoke(this);
    }

    // 기본 정렬 (순서 변경 없음, 빈 슬롯(null)만 뒤로 모음)는 함수.
    public void Sort()
        => Sort((x, y) => 0);

    // 두 슬롯의 아이템을 교환하는 함수
    public void SwapSlots(int leftSlotIndex, int rightSlotIndex)
    {
        if (leftSlotIndex == rightSlotIndex)
            return;

        var leftItem = slots[leftSlotIndex];
        var rightItem = slots[rightSlotIndex];

        // 직접 배열을 수정하는 대신 SetSlot을 사용해야 모든 데이터 구조와 이벤트가 정상적으로 처리됨.
        // 임시로 두 슬롯을 모두 비우고 다시 채우는 방식으로 안전하게 교환.
        SetSlot(leftSlotIndex, null);
        SetSlot(rightSlotIndex, null);

        SetSlot(leftSlotIndex, rightItem);
        SetSlot(rightSlotIndex, leftItem);
    }

    public void SwapSlots(Item leftItem, Item rightItem)
    {
        var leftIndex = FindIndex(leftItem);
        var rightIndex = FindIndex(rightItem);

        SwapSlots(leftIndex, rightIndex);
    }

    // 인벤토리의 모든 내용(아이템, 재화)을 초기화.
    public void Clear()
    {
        // 모든 재화 파괴
        foreach (var currency in currencies)
        {
            currency.Amount = 0;
            UnityEngine.Object.Destroy(currency);
        }

        currencies.Clear();

        // 모든 아이템 파괴
        foreach (var itemPair in itemsBySlot)
            UnityEngine.Object.Destroy(itemPair.Value);

        // 모든 배열들 초기화.
        Array.Clear(slots, 0, slots.Length);

        emptySlots.Clear();
        foreach (int index in Enumerable.Range(0, slots.Length))
            emptySlots.Add(index);

        itemsBySlot.Clear();

        onCleared?.Invoke(this);
    }

    #region Callback
    private void OnCurrencyMaxAmountChanged(Currency currency, int currentMaxAmount, int prevMaxAmount)
        => onCurrencyMaxAmountChanged?.Invoke(this, currency, currentMaxAmount, prevMaxAmount);

    private void OnCurrencyAmountChanged(Currency currency, int currenctAmount, int prevAmount)
        => onCurrencyAmountChanged?.Invoke(this, currency, currenctAmount, prevAmount);

    private void OnItemStackChanged(Item item, int currentStack, int prevStack)
    {
        int slotIndex = FindIndex(x => x == item);
        onItemStackChanged?.Invoke(this, slotIndex, item, currentStack, prevStack);

        if (currentStack == 0)
            DeleteItemAt(slotIndex, true);
    }
    #endregion

    #region Dispose
    ~Inventory() => Dispose(false);

    private bool _disposed;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        foreach (var currency in currencies)
            UnityEngine.Object.Destroy(currency);

        foreach (var pair in itemsBySlot)
            UnityEngine.Object.Destroy(pair.Value);

        if (disposing)
        {
            currencies = null;
            slots = null;
            emptySlots = null;
            itemsBySlot = null;

            onInventorySizeChanged = null;
            onCurrencyAmountChanged = null;
            onItemStackChanged = null;
            onCleared = null;
            onSorted = null;
            onSetSlot = null;
        }

        _disposed = true;
    }
    #endregion
}