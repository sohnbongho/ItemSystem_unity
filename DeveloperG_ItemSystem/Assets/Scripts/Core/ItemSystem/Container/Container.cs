using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Container<T>
{
    [SerializeField]
    private T item;
    [SerializeField]
    private int amount;

    public T Item => item;
    public int Amount
    {
        get => amount;
        set => amount = value;
    }

    public Container() { }
    public Container(T item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
    public Container(Container<T> copy)
    {
        item = copy.item;
        amount = copy.amount;
    }
}
