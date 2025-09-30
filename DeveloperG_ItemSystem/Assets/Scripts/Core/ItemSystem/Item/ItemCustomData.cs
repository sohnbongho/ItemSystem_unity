using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class ItemCustomData : ICloneable
{
    public abstract object Clone();
}