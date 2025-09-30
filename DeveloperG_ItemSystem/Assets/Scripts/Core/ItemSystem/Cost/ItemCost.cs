using UnityEngine;

[System.Serializable]
public class ItemCost : Cost
{
    [SerializeField]
    private ItemSelector itemSelector;

    public override Sprite Icon => itemSelector.Item.Icon;
    public override string DisplayName => itemSelector.Item.DisplayName;
    public override string Description => itemSelector.Item.Description;
    public override object CostObject => itemSelector;


    public override float GetValue(Entity entity, float factor = 1f)
        => itemSelector.Stack * factor;

    public override bool HasEnoughCost(Entity entity, float factor = 1f)
        => entity.Inventory.GetTotalStack(itemSelector.Item, itemSelector.Level) >= (int)GetValue(entity, factor);

    public override void UseCost(Entity entity, float factor = 1f)
    {
        var item = itemSelector.Create(entity);
        for (int i = 0; i < (int)factor; i++)
            entity.Inventory.AddItem(item, -item.Stack);
        Object.Destroy(item);
    }

    public override void AddCostTo(Entity entity, float factor = 1f)
    {
        for (int i = 0; i < (int)factor; i++)
            entity.Inventory.Store(itemSelector);
    }

    public override object Clone()
        => new ItemCost() { itemSelector = new ItemSelector(itemSelector) };
}