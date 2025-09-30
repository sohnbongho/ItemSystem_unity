using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

public class Entity : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField]
    private int inventorySize;
    [SerializeField]
    private ItemSelector[] defaultOwnedItems;    

    [Header("Equipment")]
    [SerializeField]
    private Category[] defaulEquipmentSlotCategories;

    // 찾은 소켓(Transform)을 캐싱할 Dictionary
    private Dictionary<string, Transform> socketsByName = new();
    private List<EquipmentSlot> equipmentSlots = new();
    // 현재 적용 중인 아이템 세트 효과를 추적. HashSet을 사용하여 중복 적용을 막고 빠른 조회가 가능.
    private HashSet<ItemSet> appliedItemSets = new();

    public Animator Animator { get; private set; }
    public Stats Stats { get; protected set; }
    public Inventory Inventory { get; protected set; }
    public IReadOnlyList<EquipmentSlot> EquipmentSlots => equipmentSlots;

    public event EquipmentSlot.ItemEquippedHandler onItemEquipped;
    public event EquipmentSlot.ItemUnequippedHandler onItemUnequipped;

    protected virtual void Awake()
    {
        Animator = GetComponent<Animator>();

        // 인벤토리 생성 및 기본 아이템 추가.
        Inventory = new Inventory(this, inventorySize, inventorySize == 0);
        foreach (var defaultOwnedItem in defaultOwnedItems)
            Inventory.Store(defaultOwnedItem);

        Stats = GetComponent<Stats>();
        Stats.Setup(this);

        // 에디터에서 설정된 카테고리들을 기반으로 장비 슬롯들을 생성.
        foreach (var slotCategory in defaulEquipmentSlotCategories)
            AddEquipmentSlot(slotCategory);
    }

    protected virtual void OnDestroy()
    {
        // 엔티티가 파괴될 때, 장착 중인 모든 아이템을 해제하여 효과를 정상적으로 제거하고,
        // 아이템들을 파괴하여 메모리 누수를 방지.
        foreach (var equipmentSlot in equipmentSlots)
        {
            var item = equipmentSlot.Unequip();
            if (item == null)
                continue;

            if (item.Owner == null || item.Owner == this)
                Destroy(item);
        }

        Inventory.Dispose();
    }

    protected virtual void LateUpdate()
    {
        // 각 장비 슬롯을 확인하여 장착 조건이 더 이상 충족되지 않는 아이템을 자동으로 해제
        // 실제 개발에서는 매 프레임 확인할 필요가 없다면 주기적(1초마다 등)으로 확인하는 방식으로 변경 필요
        foreach (var equipmentSlot in equipmentSlots)
        {
            if (!equipmentSlot.IsFull)
                continue;

            if (!equipmentSlot.EquippedItem.IsEquipable(this))
            {
                var unequippedItem = equipmentSlot.Unequip();
                // 이 엔티티 소유의 아이템이면 인벤토리로
                if (unequippedItem.Owner == this)
                    Inventory.Store(unequippedItem);
                // 주인이 없는 아이템이면 파괴.
                else if (unequippedItem.Owner == null)
                    Destroy(unequippedItem);
            }
        }
    }
    
    protected EquipmentSlot AddEquipmentSlot(Category category)
    {
        var slot = new EquipmentSlot(this, equipmentSlots.Count, category);
        slot.onItemEquipped += OnItemEquipped;
        slot.onItemUnequipped += OnItemUnequipped;
        
        equipmentSlots.Add(slot);

        return slot;
    }

    public virtual void TakeDamage(Entity Instigator, object causer, float damage) { }

    // 장착된 아이템으로 해당 장비 슬롯을 찾음.
    public EquipmentSlot GetEquipmentSlot(Item equippedItem)
        => equipmentSlots.FirstOrDefault(x => x.EquippedItem == equippedItem);

    // 카테고리 정보로 해당하는 장비 슬롯(들)을 찾음.
    public EquipmentSlot[] GetEquipmentSlots(string codeName)
        => equipmentSlots.Where(x => x.Category.CodeName == codeName).ToArray();
    public EquipmentSlot[] GetEquipmentSlots(Category category)
        => equipmentSlots.Where(x => x.Category.ID == category.ID).ToArray();

    // 특정 카테고리의 비어있는 장비 슬롯을 찾음.
    public EquipmentSlot FindEmptyEquipmentSlot(string codeName)
        => equipmentSlots.FirstOrDefault(x => !x.IsFull && x.Category.CodeName == codeName);
    public EquipmentSlot FindEmptyEquipmentSlot(Category categorty)
        => equipmentSlots.FirstOrDefault(x => !x.IsFull && x.Category.ID == categorty.ID);

    public void Equip(Item item)
    {
        var slot = FindEmptyEquipmentSlot(item.EquipmentCategory);

        Debug.Assert(slot != null, $"Entity::Equip({item.CodeName}) - 빈 아이템 슬롯이 존재하지 않습니다.");

        slot.Equip(item);
    }

    // 다양한 방법으로 아이템을 장착 해제하는 편의 함수들.
    public Item Unequip(int slotIndex)
        => equipmentSlots[slotIndex].Unequip();
    public Item Unequip(Item item)
        => equipmentSlots.FirstOrDefault(x => x.EquippedItem == item)?.Unequip();
    public Item Unequip(string category)
        => equipmentSlots.FirstOrDefault(x => x.Category == category)?.Unequip();
    public Item Unequip(Category category)
        => Unequip(category.CodeName);

    // Entity의 자식 Transform들을 재귀적으로 탐색하여 이름이 일치하는 소켓을 찾음.
    private Transform GetTransformSocket(Transform root, string socketName)
    {
        // A
        // - a
        // - b
        //   - 1

        if (root.name == socketName)
            return root;

        foreach (Transform child in root)
        {
            var socket = GetTransformSocket(child, socketName);
            if (socket)
                return socket;
        }

        return null;
    }

    public Transform GetTransformSocket(string socketName)
    {
        if (socketsByName.TryGetValue(socketName, out var socket))
            return socket;

        socket = GetTransformSocket(transform, socketName);
        if (socket)
            socketsByName[socketName] = socket;

        return socket;
    }

    public Transform GetTransformSocket(Category category)
        => GetTransformSocket(category.CodeName);

    public JObject ToJsonObject()
    {
        var root = new JObject();

        // 장비 슬롯 정보 저장
        var equipmentSlotArray = new JArray();
        foreach (var equipmentSlot in equipmentSlots)
        {
            var equipmentSlotObject = new JObject();

            equipmentSlotObject["slot"] = equipmentSlot.Category.CodeName;
            // 장착된 아이템이 있으면, 그 아이템의 정보도 JSON으로 변환하여 저장.
            if (equipmentSlot.EquippedItem && equipmentSlot.EquippedItem.Owner == this)
                equipmentSlotObject["equippedItem"] = equipmentSlot.EquippedItem.ToJsonObject();

            equipmentSlotArray.Add(equipmentSlotObject);
        }

        root["equipmentSlots"] = equipmentSlotArray;
        root["stats"] = Stats.ToJsonObject();
        root["inventory"] = JsonConvert.SerializeObject(Inventory);

        return root;
    }

    public void FromJsonObject(JObject jObject)
    {
        var equipmentSlotArray = jObject["equipmentSlots"].Value<JArray>();
        for (int i = 0; i < equipmentSlotArray.Count; i++)
        {
            var equipmentSlotJson = equipmentSlotArray[i];
            var savedItemJson = equipmentSlotJson["equippedItem"]?.Value<JObject>();
            if (savedItemJson != null)
            {
                string itemCodeName = savedItemJson["codeName"].Value<string>();
                // 1. 저장된 아이템 코드명으로 데이터베이스에서 원본 아이템을 찾음.
                var item = IODatabase.GetDatabase<Item>().Select(itemCodeName);
                // 2. 사본 아이템을 생성.
                var clone = item.Clone() as Item;
                // 3. 저장된 JSON 데이터로 아이템의 상태(레벨, 랜덤 스탯 등)를 복원.
                clone.FromJsonObject(savedItemJson);
                clone.Owner = this;
                // 4. 복원된 아이템을 장착.
                equipmentSlots[i].Equip(clone);
            }
        }

        Stats.FromJsonObject(jObject["stats"].Value<JObject>());

        Inventory.Dispose();
        Inventory = JsonConvert.DeserializeObject<Inventory>(jObject["inventory"].Value<string>());
        Inventory.Owner = this;
    }

    #region Callback
    private void OnItemEquipped(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject)
    {
        // 이 아이템이 속한 모든 세트를 찾음.
        var itemSets = ItemSet.FindItemSets(item);
        foreach (var itemSet in itemSets)
        {
            // 세트 효과가 적용 가능하다면
            if (itemSet.GetMaxApplicableTier(this) >= 0)
            {
                itemSet.Apply(this);
                appliedItemSets.Add(itemSet);
            }
        }

        onItemEquipped?.Invoke(owner, slot, item, spawnedItemObject);
    }

    private void OnItemUnequipped(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject)
    {
        // 해제된 아이템과 관련된 모든 세트를 찾음.
        var targetItemSets = appliedItemSets.Where(x => x.Contains(item)).ToArray();
        foreach (var targetItemSet in targetItemSets)
        {
            int maxApplicableTier = targetItemSet.GetMaxApplicableTier(this);
            // 더 이상 세트 효과를 받을 수 없으면 세트 효과를 제거.
            if (maxApplicableTier == -1)
            {
                targetItemSet.Release(this);
                appliedItemSets.Remove(targetItemSet);
            }
            // 아직 일부 효과를 받을 수 있으면 변경된 티어에 맞춰 효과를 다시 적용.
            else
                targetItemSet.Apply(this);
        }

        onItemUnequipped?.Invoke(owner, slot, item, spawnedItemObject);
    }
    #endregion
}