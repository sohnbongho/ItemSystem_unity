using System;
using UnityEngine;

[System.Serializable]
public class ItemSetBonusStat
{
    [UnderlineTitle("Option", 0)]
    [SerializeField]
    private BonusStatApplyType applyType;

    [UnderlineTitle("Stat")]
    [SerializeField]
    private Stat stat;
    [SerializeField]
    private bool isBonusScale;
    [SerializeField]
    private float value;

    public BonusStatApplyType ApplyType => applyType;
    public Stat Stat => stat;
    public bool IsBonusScale => isBonusScale;
    public float Value => value;

    public void Apply(ItemSet itemSet, Entity entity)
    {
        var entityStats = entity.Stats;
        if (applyType == BonusStatApplyType.Add)
        {
            if (isBonusScale)
                entityStats.SetBonusScale(stat, itemSet, this, value);
            else
                entityStats.SetBonusValue(stat, itemSet, this, value);
        }
        else
            entityStats.SetDefaultValue(stat, value);
    }

    public void Release(ItemSet itemSet, Entity entity)
    {
        var entityStats = entity.Stats;
        if (applyType == BonusStatApplyType.Add)
        {
            if (isBonusScale)
                entityStats.RemoveBonusScale(stat, itemSet, this);
            else
                entityStats.RemoveBonusValue(stat, itemSet, this);
        }
        else
            entityStats.SetDefaultValue(stat, stat.MinValue);
    }
}