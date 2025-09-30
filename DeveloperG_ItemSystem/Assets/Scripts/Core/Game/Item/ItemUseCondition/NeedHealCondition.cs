using UnityEngine;

[System.Serializable]
public class NeedHealCondition : EntityCondition
{
    public override bool IsPass(Entity entity)
        => !(entity.Stats as RPGStats).HP.IsMax;

    public override object Clone()
        => new NeedHealCondition();
}