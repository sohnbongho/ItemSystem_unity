using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentSlotView : MonoBehaviour, IDropHandler
{
    [Header("UI")]
    [SerializeField]
    private Image slotIconImage;
    [SerializeField]
    private ItemHolder itemHolder;

    [Header("Settings")]
    [SerializeField]
    private Category slotCategory;

    private EquipmentSlot viewingSlot;

    public Category SlotCategory => slotCategory;
    public EquipmentSlot ViewingSlot
    {
        get => viewingSlot;
        set
        {
            if (viewingSlot == value)
                return;
            
            UnregisterEvents(viewingSlot);
            viewingSlot = value;
            RegisterEvents(viewingSlot);

            itemHolder.Item = viewingSlot.EquippedItem;
            slotIconImage.sprite = viewingSlot.Category.Icon;
            slotIconImage.gameObject.SetActive(itemHolder.Item == null);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == itemHolder.gameObject)
            return;

        var droppedItemHolder = eventData.pointerDrag.GetComponent<ItemHolder>();
        if (droppedItemHolder == null)
            return;

        var owner = viewingSlot.Owner;
        var droppedItem = droppedItemHolder.Item;
        if (droppedItem.EquipmentCategory == null || droppedItem.EquipmentCategory.ID != slotCategory.ID || !droppedItem.IsEquipable(owner))
            return;

        Item viewingItem = null;
        if (viewingSlot.IsFull)
            viewingItem = viewingSlot.Unequip();

        if (droppedItem.IsEquipped)
        {
            var otherSlot = owner.GetEquipmentSlot(droppedItem);
            otherSlot.Unequip();

            if (viewingItem)
                otherSlot.Equip(viewingItem);
        }
        else
        {
            int droppedItemIndex = owner.Inventory.FindIndex(droppedItem);
            var newDroppedItem = droppedItem.Clone() as Item;
            newDroppedItem.Stack = 1;

            droppedItem.Stack -= 1;

            if (viewingItem)
            {
                if (droppedItem.Stack == 0)
                    owner.Inventory.SetSlot(droppedItemIndex, viewingItem);
                else
                    owner.Inventory.Store(viewingItem);
            }

            droppedItem = newDroppedItem;
        }

        viewingSlot.Equip(droppedItem);
        droppedItemHolder.OnEndDrag(eventData);
    }

    private void RegisterEvents(EquipmentSlot viewingSlot)
    {
        if (viewingSlot == null)
            return;

        viewingSlot.onItemEquipped += OnItemEquipped;
        viewingSlot.onItemUnequipped += OnItemUnequipped;
    }

    private void UnregisterEvents(EquipmentSlot viewingSlot)
    {
        if (viewingSlot == null)
            return;

        viewingSlot.onItemEquipped -= OnItemEquipped;
        viewingSlot.onItemUnequipped -= OnItemUnequipped;
    }

    private void OnItemEquipped(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject)
    {
        itemHolder.Item = item;
        slotIconImage.gameObject.SetActive(false);
    }

    private void OnItemUnequipped(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject)
    {
        if (!itemHolder)
            return;

        itemHolder.Item = null;
        slotIconImage.gameObject.SetActive(true);
    }
}
