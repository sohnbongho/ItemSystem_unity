using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DropTableItem
{
    [SerializeField, Min(0)]
    private float probability;
    [SerializeField]
    private int maxAmount;
    [SerializeField]
    private int minAmount;
    [SerializeReference, SubclassSelector]
    private DynamicValue value;

    public float Probability
    {
        get => probability;
        set
        {
            Debug.Assert(probability >= 0f, "DropTableItem::Probability - 확률은 0보다 낮을 수 없습니다.");
            probability = value;
        }
    }
    public int MaxAmount
    {
        get => maxAmount;
        set
        {
            Debug.Assert(value >= minAmount, "DropTableItem::MaxAmount - MaxAmount는 MinAmount보다 작아질 수 없습니다.");

            maxAmount = value;
        }
    }
    public int MinAmount
    {
        get => minAmount;
        set
        {
            Debug.Assert(value <= MaxAmount, "DropTableItem::MinAmount - MinAmount는 MaxAmount보다 커질 수 없습니다.");

            minAmount = value;
        }
    }
    public DynamicValue Value
    {
        get => value;
        set => this.value = value;
    }

    public DropTableItem() { }
    public DropTableItem(float probability, int maxAmount, int minAmount, DynamicValue value)
    {
        Probability = probability;
        MaxAmount = maxAmount;
        MinAmount = minAmount;
        Value = value;
    }

    public DropTableItemResult Select()
    {
        return new DropTableItemResult()
        {
            value = value?.Value,
            amount = Random.Range(minAmount, maxAmount + 1)
        };
    }
}

[System.Serializable]
public struct DropTableItemResult
{
    public int amount;
    public object value;
}