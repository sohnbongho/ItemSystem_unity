using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemBonusStat
{
    [UnderlineTitle("Option", 0)]
    [SerializeField]
    private BonusStatApplyType applyType;

    [UnderlineTitle("Stat")]
    [SerializeField]
    private Stat stat;
    [SerializeField]
    private float baseValue;
    [SerializeField]
    private float bonusValuePerLevel;

    [UnderlineTitle("Random")]
    [SerializeField]
    private bool isRandomValueToInt;
    [SerializeField]
    private float minRandomValue;
    [SerializeField]
    private float maxRandomValue;

    // 실제 아이템 객체에 적용될 랜덤화된 기본 스탯 값.
    private float defaultValue;

    public BonusStatApplyType ApplyType => applyType;
    public Stat Stat => stat;
    public float BaseValue => baseValue;
    // 랜덤화될 수 있는 최소 DefaultValue.
    public float MinDefaultValue => baseValue + minRandomValue;
    // 랜덤화될 수 있는 최대 DefaultValue.
    public float MaxDefaultValue => baseValue + maxRandomValue;
    public float DefaultValue
    {
        get => defaultValue;
        set => defaultValue = Mathf.Clamp(value, MinDefaultValue, MaxDefaultValue);
    }
    public float BonusValuePerLevel => bonusValuePerLevel;

    public void Randomize()
    {
        if (isRandomValueToInt)
            DefaultValue = baseValue + Random.Range((int)minRandomValue, (int)maxRandomValue + 1);
        else
            DefaultValue = baseValue + Random.Range(minRandomValue, maxRandomValue);
    }

    // 아이템의 현재 DataBonusLevel을 고려한 최종 스탯 값을 계산.
    public float GetValue(Item item)
        => DefaultValue + (item.DataBonusLevel * bonusValuePerLevel);

    public void Apply(Item item, Entity wearer)
    {
        if (applyType == BonusStatApplyType.Add)
            wearer.Stats.SetBonusValue(stat, item, this, GetValue(item));
        else
            wearer.Stats.SetDefaultValue(stat, GetValue(item));
    }

    public void Release(Item item, Entity wearer)
    {
        if (applyType == BonusStatApplyType.Add)
            wearer.Stats.RemoveBonusValue(stat, item, this);
        else
            wearer.Stats.SetDefaultValue(stat, stat.MinValue);
    }
}