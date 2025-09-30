using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class HealAction : ItemUseAction
{
    [SerializeField]
    private float value;

    public override void Use(Item item, Entity user)
        => (user.Stats as RPGStats).HP.DefaultValue += value;

    public override object Clone()
        => new HealAction() { value = value };
}
