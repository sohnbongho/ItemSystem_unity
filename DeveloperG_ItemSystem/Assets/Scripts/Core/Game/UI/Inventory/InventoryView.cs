using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryView : MonoBehaviour
{
    [SerializeField]
    private RectTransform slotViewGroup;
    [SerializeField]
    private ItemSlotView itemSlotView;

    private Inventory viewingInventory;
    private List<ItemSlotView> slotViews;

    private void Start()
    {
        // 플레이어를 찾아 인벤토리를 가져오고, 데이터 변경 이벤트에 대한 콜백 함수들을 등록.
        var playerEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<Entity>();
        viewingInventory = playerEntity.Inventory;
        viewingInventory.onSorted += OnInventorySorted;
        viewingInventory.onSetSlot += OnInventorySetSlot;

        // 인벤토리 크기만큼 슬롯 뷰(ItemSlotView)들을 생성하고 초기화.
        slotViews = new List<ItemSlotView>(viewingInventory.Size);
        for (int i = 0; i < slotViews.Capacity; i++)
        {
            var newSlotView = Instantiate(itemSlotView.gameObject, slotViewGroup).GetComponent<ItemSlotView>();
            var item = viewingInventory.Slots[i];
            newSlotView.Setup(viewingInventory, i, item);

            slotViews.Add(newSlotView);
        }
    }

    private void OnDisable()
    {
        // 인벤토리 창이 비활성화될 때, 열려있던 아이템 상세 정보 창을 닫음.
        GlobalItemView.Instance.Hide();
    }

    private void OnDestroy()
    {
        if (viewingInventory == null)
            return;

        viewingInventory.onSorted -= OnInventorySorted;
        viewingInventory.onSetSlot -= OnInventorySetSlot;
    }

    public void SortSlots()
    {
        viewingInventory.Sort((x, y) => x.Categories[0].ID.CompareTo(y.Categories[0].ID));
    }

    private void OnInventorySorted(Inventory inventory)
    {
        // 정렬된 데이터에 맞춰 모든 슬롯 뷰의 아이템을 다시 설정.
        for (int i = 0; i < inventory.Size; i++)
        {
            var item = inventory.Slots[i];
            slotViews[i].HoldingItem = item;
        }
    }

    private void OnInventorySetSlot(Inventory inventory, int slot, Item item)
    {
        slotViews[slot].HoldingItem = item;
    }
}