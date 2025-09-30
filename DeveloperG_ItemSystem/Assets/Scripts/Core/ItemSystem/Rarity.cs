using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Rarity : IdentifiedObject, IComparable, IComparable<Rarity>
{
    [SerializeField]
    private Color color = Color.white;

    public int Tier => ID;
    public bool IsLowestTier => Tier == 0;
    public bool IsHighestRarity => Tier == GetHighestRarity().Tier;
    public Color Color => color;

    #region Implicit
    // int tier = rarity(=Rarity Type)
    public static implicit operator int(Rarity rarity)
        => rarity.Tier;
    #endregion

    #region Operator
    public int CompareTo(Rarity other)
    {
        if (other == null)
            return 1;

        return Tier.CompareTo(other.Tier);
    }

    public int CompareTo(object obj)
    {
        if (obj == null)
            return 1;

        if (obj is Rarity rarityOther)
            return CompareTo(rarityOther);

        throw new ArgumentException("a rarity object is required for comparison.", "obj");
    }

    public static bool operator >(Rarity lhs, Rarity rhs) => lhs.CompareTo(rhs) > 0;
    public static bool operator <(Rarity lhs, Rarity rhs) => lhs.CompareTo(rhs) < 0;
    #endregion
}

public partial class Rarity
{
    public static Rarity FindRarity(int tier)
        => IODatabase.StaticSelect<Rarity>(x => x.Tier == tier);
    public static Rarity[] GetRarities()
        => IODatabase.GetDatabase<Rarity>().GetDatas<Rarity>();
    public static Rarity GetHighestRarity()
        => IODatabase.GetDatabase<Rarity>().Datas.Last() as Rarity;
}