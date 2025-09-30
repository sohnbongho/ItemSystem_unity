using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class ItemSetAction
{
    public abstract string Description { get; }

    public abstract void Apply(ItemSet itemSet, Entity entity);
    public abstract void Release(ItemSet itemSet, Entity entity);
}
