using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemSelector
{
    [SerializeField]
    private Item item;
    [SerializeField]
    private int level;
    [SerializeField]
    private int stack;

    public Item Item => item;
    public int Level => level;
    public int Stack => stack;

    public ItemSelector() { }
    public ItemSelector(Item item, int level, int stack)
        => (this.item, this.level, this.stack) = (item, level, stack);
    public ItemSelector(ItemSelector copy)
        : this(copy.item, copy.level, copy.stack) { }

    public Item Create(Entity owner = null)
    {
        var clone = item.Clone() as Item;
        clone.Setup(owner, level, stack);
        return clone;
    }
}