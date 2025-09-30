using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlotView : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private ItemHolder itemHolder;

    private Inventory inventory;

    public int Index { get; private set; }
    public ItemHolder ItemHolder => itemHolder;
    public Item HoldingItem
    {
        get => itemHolder.Item;
        set => itemHolder.Item = value;
    }

    public void Setup(Inventory inventory, int index, Item holdingItem)
    {
        this.inventory = inventory;
        Index = index;
        itemHolder.Item = holdingItem;
    }

    // ItemHolder가 이 슬롯 위에서 드롭되었을 때 호출되는 함수
    public void OnDrop(PointerEventData eventData)
    {
        // 자기 자신을 자기 자신 위에 드롭하는 것은 무시
        if (eventData.pointerDrag == itemHolder.gameObject)
            return;

        // 드롭된 오브젝트에서 ItemHolder 컴포넌트를 가져옴
        var droppedItemHolder = eventData.pointerDrag.GetComponent<ItemHolder>();
        // ItemHolder가 아니면 무시.
        if (droppedItemHolder == null)
            return;

        var droppedItem = droppedItemHolder.Item;
        // 만약 장비창에서 온 아이템이라면
        if (droppedItem.IsEquipped)
        {
            var wearer = droppedItem.Wearer;
            wearer.Unequip(droppedItem);

            // 현재 슬롯이 비어있다면 드롭된 아이템을 이 슬롯에 바로 배치.
            if (HoldingItem == null)
                inventory.SetSlot(Index, droppedItem);
            // 현재 슬롯에 아이템이 있다면 빈 슬롯을 찾아 저장.
            else
                inventory.Store(droppedItem);
        }
        // 인벤토리 내의 다른 슬롯에서 온 아이템이라면 이 슬롯(Index)과 드롭된 아이템이 있던 슬롯을 서로 교환
        else
            inventory.SwapSlots(Index, inventory.FindIndex(droppedItem));

        // 드롭된 아이템 홀더의 드래그 상태를 정상적으로 종료시켜줌.
        droppedItemHolder.OnEndDrag(eventData);
    }
}
