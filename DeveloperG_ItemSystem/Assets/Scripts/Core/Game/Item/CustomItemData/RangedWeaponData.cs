using UnityEngine;

[System.Serializable]
public class RangedWeaponData : ItemCustomData
{
    [SerializeField]
    private float projectileSpeed;
    [SerializeField]
    private Category additionalDamageItemCategory;

    public float ProjectileSpeed => projectileSpeed;
    public Category AdditionalDamageItemCategory => additionalDamageItemCategory;

    public override object Clone()
        => new RangedWeaponData() { projectileSpeed = projectileSpeed, additionalDamageItemCategory = additionalDamageItemCategory };
}
