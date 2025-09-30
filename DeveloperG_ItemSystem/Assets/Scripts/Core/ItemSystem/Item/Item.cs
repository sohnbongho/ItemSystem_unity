using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[ExcelConverter("ItemExcelConverter")]
public class Item : IdentifiedObject
{
    #region Event
    // 아이템 레벨 변경 시 발생하는 이벤트 델리게이트.
    public delegate void LevelChangedHandler(Item item, int currentLevel, int prevLevel);
    // 아이템 스택 수량 변경 시 발생하는 이벤트 델리게이트.
    public delegate void StackChangedHandler(Item item, int currentStack, int prevStack);
    // 아이템 사용 시 발생하는 이벤트 델리게이트.
    public delegate void UsedHandler(Item item, Entity user);
    // 아이템 장착 시 발생하는 이벤트 델리게이트.
    public delegate void EquippedHandler(Item item, Entity wearer);
    // 아이템 해제 시 발생하는 이벤트 델리게이트.
    public delegate void UnequippedHandler(Item item, Entity wearer);
    #endregion

    [SerializeField, Min(1)]
    private int maxStack = 1;
    [SerializeField]
    private bool isDeletable = true;

    [SerializeField]
    private bool isAllowLevelExceedDatas;
    [SerializeField, Min(1)]
    private int maxLevel = 1;
    [SerializeField]
    private ItemData[] itemDatas;

    private int level;
    private int stack;
    private ItemData currentData;

    public Entity Owner { get; set; }
    public Entity Wearer { get; private set; }

    public int MaxStack => maxStack;
    public int Stack
    {
        get => stack;
        set
        {
            Debug.Assert(value >= 0, $"Item.Stack = {value} - value는 0 이상여야합니다.");

            if (stack == value)
                return;

            int prevStack = stack;
            stack = Mathf.Clamp(value, 0, maxStack);
            
            onStackChanged?.Invoke(this, stack, maxStack);
        }
    }
    public int FreeStackSize => maxStack - stack;
    public bool IsFullyStacked => stack == maxStack;

    public Rarity Rarity => currentData.rarity;

    public int MaxLevel => maxLevel;
    public int Level
    {
        get => level;
        set
        {
            Debug.Assert(value > 0, $"Item.Level = {value} - value는 0보다 커야합니다.");
            Debug.Assert(value <= maxLevel , $"Item.Level = {value} - value는 {maxLevel}를 넘을 수 없습니다.");

            if (value == level)
                return;

            int prevLevel = level;
            level = value;

            // 새 레벨에 맞는 ItemData를 찾아서 currentData를 업데이트.
            // isAllowLevelExceedDatas 설정에 따라 현재 레벨 이하의 데이터 중 가장 높은 레벨의 데이터를 선택.
            var newData = itemDatas.Last(x => x.level <= level);
            if (newData.level != currentData.level)
                currentData = newData;

            onLevelChanged?.Invoke(this, level, prevLevel);
        }
    }
    // 현재 아이템 레벨과 실제 적용된 아이템 데이터의 레벨 간의 차이. 보너스 스탯 계산 등에 사용.
    public int DataBonusLevel => Mathf.Max(level - currentData.level, 0);
    public bool IsMaxLevel => level == maxLevel;

    public bool HasItemObject => currentData.gameObjectLoader.IsValid;

    public IReadOnlyList<Cost> LevelUpCosts => currentData.levelUpCosts;
    // 레벨업 가능 조건: 소유자 존재, 최대 레벨 아님, 장착 중 아님, 모든 레벨업 비용 충족.
    public bool CanLevelUp => Owner != null && !IsMaxLevel && !IsEquipped && LevelUpCosts.All(x => x.HasEnoughCost(Owner));

    public ItemCustomData CustomData => currentData.customData;

    public bool IsUseableItem => currentData.isUseable;
    public bool IsConsumable => currentData.isConsumable;
    public int NeedStackToUse => currentData.needStackToUse;
    public string UseAnimationParameter => currentData.useAnimationParameter;
    public IReadOnlyList<EntityCondition> UseConditions => currentData.useConditions;
    public IReadOnlyList<ItemUseAction> UseActions => currentData.useActions;

    public bool IsEquipableItem => currentData.isEquipable;
    public Category EquipmentCategory => currentData.equipmentCategory;
    public IReadOnlyList<ItemBonusStat> EquipBonusStats => currentData.equipBonusStats;
    public IReadOnlyList<EntityCondition> EquipConditions => currentData.equipConditions;
    public IReadOnlyList<ItemEquipAction> EquipActions => currentData.equipActions;

    public bool IsSellable => currentData.isSellable;
    public Cost Price => currentData.price;
    public float PriceValue => Price.GetValue(Owner);

    public bool IsEquipped => Wearer != null;
    public bool IsDeletable => isDeletable;

    public event StackChangedHandler onStackChanged;
    public event LevelChangedHandler onLevelChanged;
    public event UsedHandler onUsed;
    public event EquippedHandler onEquipped;
    public event UnequippedHandler onUnequipped;

    // 아이템 초기 설정. 소유자, 레벨, 스택, 임시 여부 등을 설정하고 보너스 스탯을 랜덤화.
    public void Setup(Entity owner, int level, int stack)
    {
        Owner = owner;
        // Level 프로퍼티를 통해 currentData가 설정됨.
        Level = level;
        Stack = stack;;

        // 모든 ItemData 레벨에 대해 EquipBonusStats의 DefaultValue를 랜덤화.
        // 아이템 획득 시점에 모든 레벨 별 각 보너스 스탯의 기본값이 결정되도록 함.
        foreach (var itemData in itemDatas)
        {
            foreach (var equipBonusStat in itemData.equipBonusStats)
                equipBonusStat.Randomize();
        }
    }

    // 다른 아이템 객체로부터 상태를 복사하여 설정.
    // 원본 아이템의 랜덤화된 보너스 스탯 값(DefaultValue)을 그대로 복사.
    private void Setup(Item copy)
    {
        Debug.Assert(copy.ID == ID, $"Item({CodeName})::Setup({copy.CodeName}) - Copy는 같은 Item끼리만 가능합니다.");

        Owner = copy.Owner;
        Level = copy.Level;
        Stack = copy.Stack;

        for (int i = 0; i < itemDatas.Length; i++)
        {
            var itemData = itemDatas[i];
            var copyItemData = copy.itemDatas[i];

            // 원본 아이템의 각 ItemData에 있는 equipBonusStats의 DefaultValue를 복사.
            for (int j = 0; j < itemData.equipBonusStats.Length; j++)
                itemData.equipBonusStats[j].DefaultValue = copyItemData.equipBonusStats[j].DefaultValue;
        }
    }

    public void Setup(int level, int stack)
        => Setup(null, level, stack);

    public void Setup()
        => Setup(null, 1, 1);

    // 아이템의 게임 오브젝트 객체를 생성.
    // isLinkingItemLifeWithObject가 true면 생성된 게임 오브젝트 파괴 시 이 아이템 객체도 같이 파괴됨.
    public ItemObject CreateItemObject(Transform parent, bool instantiateInWorldSpace, bool isLinkingItemLifeWithObject = false)
    {
        // 원본 Item 객체에서 직접 호출된 경우
        if (!IsClone)
        {
            var clone = Clone() as Item;
            clone.Setup();
            return clone.CreateItemObject(parent, instantiateInWorldSpace, isLinkingItemLifeWithObject);
        }
        // 사본 Item 객체에서 호출된 경우
        else
        {
            Debug.Assert(HasItemObject, $"Item({CodeName})::CreateItemObject - itemObject가 존재하지 않습니다.");

            var clone = currentData.gameObjectLoader.Instantiate(parent, instantiateInWorldSpace);
            var itemObject = clone.GetComponent<ItemObject>() ?? clone.AddComponent<ItemObject>();
            itemObject.Setup(this, isLinkingItemLifeWithObject);

            return itemObject;
        }
    }

    public ItemObject CreateItemObject(bool isLinkingItemLifeWithObject = false)
        => CreateItemObject(null, true, isLinkingItemLifeWithObject);

    // Entity가 이 아이템을 사용할 수 있는지 확인.
    public bool IsUseable(Entity user)
        => IsUseableItem && UseConditions.All(x => x.IsPass(user)) && Stack >= NeedStackToUse;

    // Entity가 이 아이템을 장착할 수 있는지 확인.
    public bool IsEquipable(Entity wearer)
        => IsEquipableItem && EquipConditions.All(x => x.IsPass(wearer));

    public void LevelUp()
    {
        Debug.Assert(CanLevelUp, $"Item({CodeName})::LevelUp - Level Up 조건을 충족하지 못했습니다.");

        foreach (var cost in LevelUpCosts)
            cost.UseCost(Owner);

        // 레벨 증가 (Level 프로퍼티의 Setter에서 currentData 업데이트 및 이벤트 발생)
        Level++;
    }

    public void Use(Entity user)
    {
        Debug.Assert(IsUseable(user), $"Item({CodeName})::Use - 사용 가능한 상태가 아닙니다.");

        // 소모성 아이템이면 스택 감소
        if (IsConsumable)
            Stack -= NeedStackToUse;

        // 사용 액션 실행
        foreach (var useAction in UseActions)
            useAction.Use(this, user);

        // 사용 애니메이션 재생
        if (!string.IsNullOrEmpty(UseAnimationParameter))
            user.Animator.SetTrigger(UseAnimationParameter);

        onUsed?.Invoke(this, user);
    }

    public void OnEquip(Entity wearer)
    {
        Debug.Assert(IsEquipable(wearer), $"Item({CodeName})::OnEquip - 장착 가능한 상태가 아닙니다.");

        Wearer = wearer;

        // 보너스 스탯 적용
        foreach (var bonusStat in EquipBonusStats)
            bonusStat.Apply(this, Wearer);

        // 장착 액션 실행
        foreach (var equipAction in EquipActions)
            equipAction.Equip(this, Wearer);

        onEquipped?.Invoke(this, wearer);
    }

    public void OnUnequip()
    {
        Debug.Assert(IsEquipped, $"Item({CodeName})::OnUnequip - 아이템이 장착중이 아닙니다.");

        // 적용된 보너스 스탯 해제
        foreach (var bonusStat in EquipBonusStats)
            bonusStat.Release(this, Wearer);

        // 장착 해제 액션 실행
        foreach (var equipAction in EquipActions)
            equipAction.Unequip(this, Wearer);

        var prevWearer = Wearer;
        Wearer = null;

        onUnequipped?.Invoke(this, prevWearer);
    }

    // 레벨, 스택, 그리고 각 ItemData별 EquipBonusStats의 'DefaultValue'(랜덤화된 값)를 저장.
    public override JObject ToJsonObject()
    {
        var root = base.ToJsonObject();
        root["level"] = level;
        root["stack"] = stack;

        // 모든 ItemData의 보너스 스탯들을 저장할 JArray
        var bonusStats = new JArray();
        root["bonusStats"] = bonusStats;

        foreach (var itemData in itemDatas)
        {
            // 현재 itemData의 equipBonusStats에서 각 스탯의 DefaultValue를 가져와 JArray로 만듬.
            var defaultValues = itemData.equipBonusStats.Select(x => x.DefaultValue);
            bonusStats.Add(new JArray(defaultValues));
        }

        /* ex. Dagger.ToJsonObject
         * {
         *  "id": 4,
         *  "codeName": "DAGGER",
         *  "level": 1,
         *  "stack": 1,
         *  "bonusStats": [
         *    [
         *       9.0,
         *       2.0,
         *       2.0
         *    ]
         *   ]
         *  }
         */

        return root;
    }

    public override void FromJsonObject(JObject jObject)
    {
        base.FromJsonObject(jObject);

        // Level 프로퍼티를 통해 currentData도 업데이트됨.
        Level = jObject["level"].Value<int>();
        Stack = jObject["stack"].Value<int>();

        var bonusStats = jObject["bonusStats"].Value<JArray>();
        for (int i = 0; i < bonusStats.Count; i++)
        {
            var bonusValues = bonusStats[i].Value<JArray>();
            for (int j = 0; j < bonusValues.Count; j++)
                itemDatas[i].equipBonusStats[j].DefaultValue = bonusValues[j].Value<float>();
        }
    }

    public override object Clone()
    {
        var clone = base.Clone() as Item;
        // 이 객체가 이미 복제본이라면, 새 복제본에게 현재 복제본(this)의 상태(랜덤화된 스탯 포함)를 그대로 전달.
        if (IsClone)
            clone.Setup(this);

        return clone;
    }
}