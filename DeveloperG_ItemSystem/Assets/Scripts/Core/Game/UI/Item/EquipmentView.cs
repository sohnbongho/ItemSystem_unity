using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentView : MonoBehaviour
{
    [SerializeField]
    private EquipmentSlotView[] slotViews;

    void Start()
    {
        var playerEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<Entity>();
        var remainEquipmentSlots = new List<EquipmentSlot>(playerEntity.EquipmentSlots);

        foreach (var slotView in slotViews)
        {
            var targetSlotIndex = remainEquipmentSlots.FindIndex(x => x.Category.ID == slotView.SlotCategory.ID);
            if (targetSlotIndex >= 0)
            {
                slotView.ViewingSlot = remainEquipmentSlots[targetSlotIndex];
                remainEquipmentSlots.RemoveAt(targetSlotIndex);
            }
            else
                slotView.gameObject.SetActive(false);
        }
    }
}
