using Newtonsoft.Json.Linq;
using UnityEngine;

public class RPGStats : Stats
{
    public Stat MaxHP { get; private set; }
    public Stat HP { get; private set; }
    public Stat Damage { get; private set; }
    public Stat AttackRange { get; private set; }
    public Stat AttackSpeed { get; private set; }
    public Stat Defense { get; private set; }

    public override void Setup(Entity entity)
    {
        base.Setup(entity);

        MaxHP = GetStat("MAX_HP");
        HP = GetStat("HP");
        Damage = GetStat("DAMAGE");
        AttackSpeed = GetStat("ATTACK_SPEED");
        AttackRange = GetStat("ATTACK_RANGE");
        Defense = GetStat("DEFENSE");

        HP.MaxValue = MaxHP.Value;
        HP.DefaultValue = MaxHP.Value;
        MaxHP.onValueChanged += (Stat stat, float currentValue, float prevValue) => HP.MaxValue = currentValue;
    }

    public override void FromJsonObject(JObject jObject)
    {
        base.FromJsonObject(jObject);
        HP.DefaultValue = MaxHP.Value;
    }
}
