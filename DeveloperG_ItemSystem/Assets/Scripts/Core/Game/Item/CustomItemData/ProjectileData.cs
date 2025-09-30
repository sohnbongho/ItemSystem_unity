using UnityEngine;

[System.Serializable]
public class ProjectileData : ItemCustomData
{
    [SerializeField]
    private float additionalDamage;

    public float AdditionalDamage => additionalDamage;

    public override object Clone()
        => new ProjectileData() { additionalDamage = additionalDamage };
}
