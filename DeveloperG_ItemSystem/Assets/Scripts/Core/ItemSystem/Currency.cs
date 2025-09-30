using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Currency : IdentifiedObject
{
    #region Event
    public delegate void AmountChangedHandler(Currency currency, int currentAmount, int prevAmount);
    #endregion

    [SerializeField]
    private int maxAmount = int.MaxValue;

    private int amount;

    public int MaxAmount
    {
        get => maxAmount;
        set
        {
            Debug.Assert(value >= amount, $"Currency({CodeName}) - MaxAmount({value})는 Amount({maxAmount})를 보다 크거나 같아야합니다.");

            if (maxAmount == value)
                return;

            int prevAmount = maxAmount;
            maxAmount = value;

            onMaxAmountChanged?.Invoke(this, maxAmount, prevAmount);
        }
    }

    public int Amount
    {
        get => amount;
        set
        {
            Debug.Assert(value <= maxAmount, $"Currency({CodeName}) - value({value})는 MaxAmount({maxAmount})를 넘을 수 없습니다.");

            if (amount == value)
                return;

            int prevAmount = amount;
            amount = value;

            onAmountChanged?.Invoke(this, amount, prevAmount);
        }
    }

    public event AmountChangedHandler onMaxAmountChanged;
    public event AmountChangedHandler onAmountChanged;

    public override JObject ToJsonObject()
    {
        var root = base.ToJsonObject();
        root["maxAmount"] = maxAmount;
        root["amount"] = amount;

        return root;
    }

    public override void FromJsonObject(JObject jObject)
    {
        base.FromJsonObject(jObject);

        var maxAmountObject = jObject["maxAmount"];
        var amountObject = jObject["amount"];

        maxAmount = maxAmountObject.Value<int>();
        amount = amountObject.Value<int>();
    }

    public override object Clone()
    {
        var clone = base.Clone() as Currency;

        clone.maxAmount = maxAmount;
        clone.amount = amount;

        return clone;
    }
}