using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if USE_ADDRESSABLES
using UnityEngine.AddressableAssets;
#endif

[System.Serializable]
public class EquipmentSlot
{
    #region Event
    public delegate void ItemEquippedHandler(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject);
    public delegate void ItemUnequippedHandler(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject);
    #endregion

    // 이 슬롯에 장착할 수 있는 아이템의 종류
    private Category category;
    private Item equippedItem;
    // 아이템의 외형(게임 오브젝트)이 부착될 캐릭터의 특정 위치(Transform).
    private Transform itemObjectSocket;

    public Entity Owner { get; private set; }
    // Entity의 장비 슬롯 목록 내에서의 배열 인덱스.
    public int Index { get; private set; }
    public Category Category => category;
    // 아이템이 부착될 소켓(Transform)을 반환.
    // 처음 접근할 때 Owner로부터 소켓을 찾아 캐싱하는 '지연 로딩(Lazy Loading)' 방식을 사용.
    public Transform ItemObjectSocket
    {
        get
        {
            if (itemObjectSocket == null)
                itemObjectSocket = Owner.GetTransformSocket(category);
            return itemObjectSocket;
        }
    }

    public Item EquippedItem => equippedItem;
    // 생성된 아이템의 게임 오브젝트.
    public ItemObject SpawnedItemObject { get; private set; }

    public bool IsFull => equippedItem != null;

    public event ItemEquippedHandler onItemEquipped;
    public event ItemUnequippedHandler onItemUnequipped;

    public EquipmentSlot() { }
    public EquipmentSlot(Entity owner, int index, Category category)
    {
        Owner = owner;
        Index = index;
        this.category = category;
    }

    public void Equip(Item item)
    {
        Debug.Assert(!IsFull, $"EquipmentSlot::Equip({item.CodeName}) - 슬롯에 아이템이 장착되어 있습니다.");
        Debug.Assert(category.ID == item.EquipmentCategory.ID, $"EquipmentSlot::Equip({item.CodeName}) - Category가 일치하지 않는 Slot입니다.");

        equippedItem = item;
        equippedItem.OnEquip(Owner);

        // 아이템이 시각적 외형(게임 오브젝트)을 가지고 있다면, 소켓 위치에 생성.
        if (equippedItem.HasItemObject)
            SpawnedItemObject = equippedItem.CreateItemObject(ItemObjectSocket, false);

        onItemEquipped?.Invoke(Owner, this, equippedItem, SpawnedItemObject);
    }

    public Item Unequip()
    {
        if (!IsFull)
            return null;

        // 생성되었던 아이템 외형 게임 오브젝트를 파괴.
        if (SpawnedItemObject)
        {
#if USE_ADDRESSABLES
            if (!Addressables.ReleaseInstance(SpawnedItemObject.gameObject))
                GameObject.Destroy(SpawnedItemObject.gameObject);
#else
            GameObject.Destroy(SpawnedItemObject.gameObject);
#endif
        }
        
        var prevEquippedItem = equippedItem;
        equippedItem.OnUnequip();
        equippedItem = null;

        onItemUnequipped?.Invoke(Owner, this, prevEquippedItem, SpawnedItemObject);

        // 해제된 아이템을 반환하여, 호출한 쪽(예: Entity)에서 인벤토리로 옮기는 등의 후처리를 할 수 있게 함.
        return prevEquippedItem;
    }

    public bool IsCategory(string codeName)
        => category == codeName;
    public bool IsCategory(Category category)
        => this.category.ID == category.ID;
}