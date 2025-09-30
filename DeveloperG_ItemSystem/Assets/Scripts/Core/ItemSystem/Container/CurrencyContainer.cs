using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CurrencyContainer : Container<Currency>
{
    public CurrencyContainer() { }
    public CurrencyContainer(Currency currency, int amount) : base(currency, amount) { }
    public CurrencyContainer(CurrencyContainer copy) : base(copy.Item, copy.Amount) { }
}
