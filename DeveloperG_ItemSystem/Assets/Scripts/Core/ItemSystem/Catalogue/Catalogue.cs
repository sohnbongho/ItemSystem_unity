using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Catalogue : IdentifiedObject
{
    [SerializeField]
    private Merchandise[] merchandises;

    public IReadOnlyList<Merchandise> Merchandises => merchandises;
    public int Count => merchandises.Length;

    public bool IsBuyable(int index, Entity entity, int stack = 1)
    {
        var merchandise = merchandises[index];

        Debug.Assert(stack > 0, $"Merchandise({merchandise.ItemSelector.Item.CodeName})::IsSellable - Stack({stack})은 0보다 커야합니다.");

        if (merchandise.IsOutOfStock || (!merchandise.IsInfiniteStock && merchandise.RemainStock < stack))
            return false;

        return merchandise.Price.HasEnoughCost(entity, stack);
    }

    public void SellTo(int index, Entity entity, int stack = 1)
    {
        var merchandise = merchandises[index];

        Debug.Assert(IsBuyable(index, entity, stack), $"Merchandise::SellTo({stack}) - 구입할 수 있는 상태가 아닙니다.");

        merchandise.Price.UseCost(entity, stack);

        for (int i = 0; i < stack; i++)
            entity.Inventory.Store(merchandise.ItemSelector);

        merchandise.RemainStock -= stack;
    }

    public void Restock(int index)
        => merchandises[index].Restock();

    public void RestockAll()
    {
        for (int i = 0; i < merchandises.Length; i++)
            Restock(i);
    }

    public int FindIndex(Merchandise merchandise)
        => Array.FindIndex(merchandises, x => x == merchandise);

    public override object Clone()
    {
        var clone = base.Clone() as Catalogue;
        clone.RestockAll();
        return clone;
    }
}
