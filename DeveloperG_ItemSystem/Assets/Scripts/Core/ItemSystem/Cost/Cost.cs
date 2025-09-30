using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class Cost : ICloneable
{
    public virtual Sprite Icon { get; }
    public virtual string DisplayName { get; }
    public virtual string Description { get; }
    public abstract object CostObject { get; }

    public abstract bool HasEnoughCost(Entity entity, float factor = 1f);
    public abstract void UseCost(Entity entity, float factor = 1f);
    public abstract void AddCostTo(Entity entity, float factor = 1f);
    public abstract float GetValue(Entity entity, float factor = 1f);
    public abstract object Clone();
}
