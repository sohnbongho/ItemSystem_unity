using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Merchandise
{
    [SerializeField, Min(0)]
    private int maxStock;
    [SerializeReference, SubclassSelector]
    private Cost price;
    [SerializeField]
    private ItemSelector itemSelector;

    private int remainStock;

    public Cost Price => price;
    public ItemSelector ItemSelector => itemSelector;
    public int MaxStock => maxStock;
    public int RemainStock
    {
        get => remainStock;
        set => remainStock = Mathf.Clamp(value, 0, maxStock);
    }

    // maxStock이 0으로 설정되면 수량이 '무한'임을 뜻함.
    public bool IsInfiniteStock => maxStock == 0;
    public bool IsOutOfStock => !IsInfiniteStock && remainStock == 0;

    public void Restock()
    {
        remainStock = maxStock;
    }
}
