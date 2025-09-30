using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class ItemSetTier
{
    [SerializeField]
    private int needEquippedCount;

    [Space]
    [SerializeField]
    private ItemSetBonusStat[] bonusStats;

    [Space]
    [SerializeReference, SubclassSelector]
    private ItemSetAction[] actions;

    private List<Entity> targetEntities = new();

    public int NeedEquippedCount => needEquippedCount;
    public IReadOnlyList<ItemSetBonusStat> BonusStats => bonusStats;
    public IReadOnlyList<ItemSetAction> Actions => actions;

    public void Apply(ItemSet itemSet, Entity entity)
    {
        if (targetEntities.Contains(entity))
            return;

        targetEntities.Add(entity);

        foreach (var bonusStat in bonusStats)
            bonusStat.Apply(itemSet, entity);

        foreach (var action in actions)
            action.Apply(itemSet, entity);
    }

    public void Release(ItemSet itemSet, Entity entity)
    {
        if (!targetEntities.Contains(entity))
            return;

        targetEntities.Remove(entity);

        foreach (var bonusStat in bonusStats)
            bonusStat.Release(itemSet, entity);

        foreach (var action in actions)
            action.Release(itemSet, entity);
    }
}
