using UnityEngine;

[System.Serializable]
public class HasItemCondition : EntityCondition
{
    [SerializeField]
    private Category itemCategory;

    public override bool IsPass(Entity entity)
        => entity.Inventory.HasItem(x => x.HasCategory(itemCategory));

    public override object Clone()
        => new HasItemCondition();
}
