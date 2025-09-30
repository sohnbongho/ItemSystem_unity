using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangedWeapon : Weapon
{
    [Header("Projectile")]
    [SerializeField]
    private Projectile projectile;
    [SerializeField]
    private Transform projectileSpawnPivot;

    public override void AttackTo(Entity target)
    {
        var clone = Instantiate(projectile.gameObject, projectileSpawnPivot.position, Owner.transform.rotation);
        var data = ItemInfo.CustomData as RangedWeaponData;
        var damage = Damage;
        var additionalDamageItemCategory = data.AdditionalDamageItemCategory;

        if (additionalDamageItemCategory != null)
        {
            var findedItem = Owner.Inventory.FindItem(additionalDamageItemCategory).Value;
            if (findedItem != null)
            {
                var projectileData = findedItem.CustomData as ProjectileData;
                damage += projectileData.AdditionalDamage;

                findedItem.Stack -= 1;
            }
        }

        clone.GetComponent<Projectile>().Setup(Owner, target, damage, data.ProjectileSpeed);
    }
}
