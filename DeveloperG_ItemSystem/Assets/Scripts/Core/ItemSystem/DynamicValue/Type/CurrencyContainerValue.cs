using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CurrencyContainerValue : DynamicValue
{
    [SerializeField]
    private CurrencyContainer valueContainer;

    public override object Value => valueContainer;

    public CurrencyContainerValue() { }
    public CurrencyContainerValue(CurrencyContainer value)
        => valueContainer = value;

    public override string ToString()
        => valueContainer.Item ? $"{valueContainer.Item.CodeName} x {valueContainer.Amount}" : "null";
}