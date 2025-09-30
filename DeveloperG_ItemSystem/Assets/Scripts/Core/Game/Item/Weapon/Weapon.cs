using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Weapon : ItemObject
{
    [Header("Default")]
    [SerializeField]
    private Stat damageStat;
    [SerializeField]
    private AnimatorOverrideController weaponAnimatorController;

    public float Damage => Owner.Stats.GetValue(damageStat);

    private void OnDisable()
    {
        TrySetWearerAnimatorController(null);
    }

    private void OnEnable()
    {
        TrySetWearerAnimatorController(weaponAnimatorController);
    }

    public override void Setup(Item itemInfo, bool isLinkingItemLifeWithObject)
    {
        base.Setup(itemInfo, isLinkingItemLifeWithObject);

        TrySetWearerAnimatorController(weaponAnimatorController);
    }

    private void TrySetWearerAnimatorController(RuntimeAnimatorController animatorController)
    {
        if (ItemInfo?.Wearer)
            (ItemInfo.Wearer as RPGEntity).RuntimeAnimatorController = animatorController;
    }

    public abstract void AttackTo(Entity target);
}
