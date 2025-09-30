using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class ItemEquipAction : ICloneable
{
    public abstract void Equip(Item item, Entity wearer);
    public abstract void Unequip(Item item, Entity wearer);

    public abstract object Clone();
}