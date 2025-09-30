using NPOI.SS.Formula.Functions;
using UnityEngine;

[System.Serializable]
public abstract class ItemLevelUpCondition : Condition<Entity>
{
    public override bool IsPass(Entity entity)
    {
        return false;
    }
}
