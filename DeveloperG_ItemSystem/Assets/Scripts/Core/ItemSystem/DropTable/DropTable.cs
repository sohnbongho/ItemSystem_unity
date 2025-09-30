using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum DropTableSelectMethod
{
    Unify,
    Individual
}

public class DropTable : IdentifiedObject
{
    [SerializeField]
    private DropTableSelectMethod selectMethod;
    [SerializeField]
    private List<DropTableItem> items = new();

    public DropTableSelectMethod SelectMethod
    {
        get => selectMethod;
        set => selectMethod = value;
    }
    public IReadOnlyList<DropTableItem> Items => items;
    public int Count => items.Count;

    public DropTableItemResult Select()
    {
        var randomItems = items.Select(x => new RandomItem<DropTableItem>(x, x.Probability));
        return RandomHelper.Select(randomItems).data.Select();
    }

    public DropTableItemResult[] Selects()
    {
        if (selectMethod == DropTableSelectMethod.Individual)
        {
            var randomItems = items.Select(x => new RandomItem<DropTableItem>(x, x.Probability));
            return RandomHelper.SelectIndividually(randomItems).Select(x => x.data.Select()).ToArray();
        }
        else
            return new[] { Select() };
    }

    public void EqualizeProbabilities()
    {
        if (Count == 0)
            return;

        float probability = 1f / Count;
        foreach (var item in items)
            item.Probability = probability;
    }
}
