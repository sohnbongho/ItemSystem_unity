using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Recipe : IdentifiedObject
{
    [SerializeField]
    private ItemSelector resultSelector;
    [SerializeField]
    private ItemSelector[] ingredients;

    public ItemSelector ResultSelector => resultSelector;
    public IReadOnlyList<ItemSelector> Ingredients => ingredients;

    public bool CanMix(Entity entity)
        => ingredients.All(x => entity.Inventory.GetTotalStack(x.Item, x.Level) >= x.Stack);

    public Item Mix(Entity entity)
    {
        Debug.Assert(CanMix(entity), $"Recipe({CodeName})::Mix - 재료가 부족합니다.");

        var inventory = entity.Inventory;

        foreach (var ingredient in ingredients)
            inventory.AddItem(ingredient.Item, -ingredient.Stack);

        var item = resultSelector.Create(entity);

        return item;
    }
}