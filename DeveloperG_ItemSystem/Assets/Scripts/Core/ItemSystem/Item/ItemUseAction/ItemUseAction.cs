using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public abstract class ItemUseAction : ICloneable
{
    public abstract void Use(Item item, Entity user);
    public abstract object Clone();
}