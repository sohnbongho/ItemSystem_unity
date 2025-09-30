using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeWeapon : Weapon
{
    public override void AttackTo(Entity target)
    {
        target.TakeDamage(Owner, this, Damage);
    }
}
