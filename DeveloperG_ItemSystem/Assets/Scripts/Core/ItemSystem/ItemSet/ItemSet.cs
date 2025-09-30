using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemSet : IdentifiedObject
{
    [SerializeField]
    private Item[] items;
    [SerializeField]
    private ItemSetTier[] tiers;

    public IReadOnlyList<Item> Items => items;
    public IReadOnlyList<ItemSetTier> Tiers => tiers;
    public int ItemCount => items.Length;
    public int TierCount => tiers.Length;

    public bool Contains(Item item)
        => items.Any(x => x.ID == item.ID);

    public int CountEquippedSetItems(Entity entity)
        => entity.EquipmentSlots.Count(x => x.IsFull && items.Any(y => x.EquippedItem.ID == y.ID));

    public int GetMaxApplicableTier(Entity entity)
    {
        int equippedCount = CountEquippedSetItems(entity);
        int applicableTier = -1;

        for (int i = 0; i < TierCount; i++)
        {
            if (tiers[i].NeedEquippedCount <= equippedCount)
                applicableTier = i;
            else
                break;
        }

        return applicableTier;
    }

    public void Apply(Entity entity)
    {
        var maxApplicableTier = GetMaxApplicableTier(entity);

        for (int i = 0; i < TierCount; i++)
        {
            var tier = tiers[i];
            if (i <= maxApplicableTier)
                tier.Apply(this, entity);
            else
                tier.Release(this, entity);
        }
    }

    public void Release(Entity enttiy)
    {
        foreach (var tier in tiers)
            tier.Release(this, enttiy);
    }

    public static ItemSet[] FindItemSets(Item item)
    {
        var findedItemSets = IODatabase.GetDatabase<ItemSet>().Selects<ItemSet>(x => x.Contains(item));
        return findedItemSets;
    }
}
