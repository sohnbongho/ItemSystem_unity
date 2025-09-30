using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class DynamicValue
{
    public abstract object Value { get; }

    public override abstract string ToString();
}