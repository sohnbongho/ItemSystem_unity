using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemSelectorValue : DynamicValue
{
    [SerializeField]
    private ItemSelector valueSelector;

    public override object Value => valueSelector;

    public ItemSelectorValue() { }
    public ItemSelectorValue(ItemSelector value)
    {
        valueSelector = value;
    }

    public override string ToString()
        => valueSelector.Item ? $"Lv.{valueSelector.Level} {valueSelector.Item.CodeName} x {valueSelector.Stack}" : "null";
}
