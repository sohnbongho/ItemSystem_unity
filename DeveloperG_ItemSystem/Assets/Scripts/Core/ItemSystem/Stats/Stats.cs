using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stats : MonoBehaviour
{
    [Space]
    [SerializeField]
    private StatOverride[] statOverrides;

    private Stat[] stats;

    public Entity Owner { get; private set; }
    public IReadOnlyList<Stat> All => stats;

    public virtual void Setup(Entity entity)
    {
        Owner = entity;
        stats = statOverrides.Select(x => x.CreateStat()).ToArray();
    }
    
    private void OnDestroy()
    {
        foreach (var stat in stats)
            Destroy(stat);
        stats = null;
    }

    public Stat GetStat(int id)
        => stats.FirstOrDefault(x => x.ID == id);

    public Stat GetStat(string codeName)
        => stats.FirstOrDefault(x => x.CodeName == codeName);

    public Stat GetStat(Stat stat)
    {
        Debug.Assert(stat != null, $"Stats::GetStat - stat은 null이 될 수 없습니다.");
        return GetStat(stat.ID);
    }

    #region Value
    public float GetValue(Stat stat)
        => GetStat(stat).Value;

    public float GetDefaultValue(Stat stat)
        => GetStat(stat).DefaultValue;

    public void SetDefaultValue(Stat stat, float value)
        => GetStat(stat).DefaultValue = value;

    public void IncreaseDefaultValue(Stat stat, float value)
        => GetStat(stat).DefaultValue += value;
    #endregion

    #region BonusValue
    public void SetBonusValue(Stat stat, object key, float value)
        => GetStat(stat).SetBonusValue(key, value);
    public void SetBonusValue(Stat stat, object key, object subKey, float value)
        => GetStat(stat).SetBonusValue(key, subKey, value);

    public float GetBonusValue(Stat stat)
        => GetStat(stat).BonusValue;
    public float GetBonusValue(Stat stat, object key)
        => GetStat(stat).GetBonusValue(key);
    public float GetBonusValue(Stat stat, object key, object subKey)
        => GetStat(stat).GetBonusValue(key, subKey);
    
    public void RemoveBonusValue(Stat stat, object key)
        => GetStat(stat).RemoveBonusValue(key);
    public void RemoveBonusValue(Stat stat, object key, object subKey)
        => GetStat(stat).RemoveBonusValue(key, subKey);

    public bool ContainsBonusValue(Stat stat, object key)
        => GetStat(stat).ContainsBonusValue(key);
    public bool ContainsBonusValue(Stat stat, object key, object subKey)
        => GetStat(stat).ContainsBonusValue(key, subKey);
    #endregion

    #region BonusScale
    public void SetBonusScale(Stat stat, object key, float value)
        => GetStat(stat).SetBonusScale(key, value);
    public void SetBonusScale(Stat stat, object key, object subKey, float value)
        => GetStat(stat).SetBonusScale(key, subKey, value);

    public float GetBonusScale(Stat stat)
        => GetStat(stat).BonusScale;
    public float GetBonusScale(Stat stat, object key)
        => GetStat(stat).GetBonusScale(key);
    public float GetBonusScale(Stat stat, object key, object subKey)
        => GetStat(stat).GetBonusScale(key, subKey);

    public void RemoveBonusScale(Stat stat, object key)
        => GetStat(stat).RemoveBonusScale(key);
    public void RemoveBonusScale(Stat stat, object key, object subKey)
        => GetStat(stat).RemoveBonusScale(key, subKey);

    public bool ContainsBonusScale(Stat stat, object key)
        => GetStat(stat).ContainsBonusScale(key);
    public bool ContainsBonusScale(Stat stat, object key, object subKey)
        => GetStat(stat).ContainsBonusScale(key, subKey);
    #endregion

    public virtual JObject ToJsonObject()
    {
        var root = new JObject();

        var statsArray = new JArray();
        foreach (var stat in stats)
            statsArray.Add(stat.ToJsonObject());

        root["stats"] = statsArray;

        return root;
    }

    public virtual void FromJsonObject(JObject jObject)
    {
        var stats = jObject["stats"].Value<JArray>();
        foreach (JObject stat in stats)
            GetStat(stat["id"].Value<int>()).FromJsonObject(stat);
    }

#if UNITY_EDITOR
    [ContextMenu("PrintJson")]
    private void PrintJson()
    {
        Debug.Log(ToJsonObject().ToString());
    }

    [ContextMenu("LoadStats")]
    private void LoadStats()
    {
        var stats = Resources.LoadAll<Stat>("Stat").OrderBy(x => x.ID);
        statOverrides = stats.Select(x => new StatOverride(x)).ToArray();
    }
#endif
}