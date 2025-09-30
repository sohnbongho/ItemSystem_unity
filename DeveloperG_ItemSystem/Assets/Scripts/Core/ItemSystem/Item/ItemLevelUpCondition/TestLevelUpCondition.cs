using UnityEngine;

[System.Serializable]
public class TestLevelUpCondition : EntityCondition
{
    [SerializeField]
    private int test;

    public override bool IsPass(Entity data)
    {
        return false;
    }

    public override object Clone()
        => new TestLevelUpCondition() { test = test };
}
