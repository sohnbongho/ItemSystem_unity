using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CurrencyCost : Cost
{
    [SerializeField]
    private CurrencyContainer currencyContainer;

    public override Sprite Icon => currencyContainer.Item.Icon;
    public override string DisplayName => currencyContainer.Item.DisplayName;
    public override string Description => currencyContainer.Item.Description;
    public override object CostObject => currencyContainer;

    public override float GetValue(Entity entity, float factor = 1f)
        => currencyContainer.Amount * factor;

    public override bool HasEnoughCost(Entity entity, float factor = 1f)
        => entity.Inventory.GetAmount(currencyContainer.Item) >= GetValue(entity, factor);

    public override void UseCost(Entity entity, float factor = 1f)
        => entity.Inventory.AddAmount(currencyContainer.Item, -(int)GetValue(entity, factor));

    public override void AddCostTo(Entity entity, float factor = 1f)
        => entity.Inventory.AddAmount(currencyContainer.Item, (int)GetValue(entity, factor));

    public override object Clone()
        => new CurrencyCost() { currencyContainer = new CurrencyContainer(currencyContainer) };
}
