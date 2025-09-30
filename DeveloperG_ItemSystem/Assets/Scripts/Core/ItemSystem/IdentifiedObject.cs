using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "IdentifiedObject", menuName = "ItemSystem/IdentifiedObject")]
public class IdentifiedObject : ScriptableObject, ICloneable
{
    [SerializeField]
    private Category[] categories;

    [SerializeField]
    private int id;
    [SerializeField]
    private Sprite icon;
    [SerializeField]
    private string codeName;
    [SerializeField]
    private string displayName;
    [SerializeField]
    private string description;

    public IReadOnlyList<Category> Categories => categories;
    public Sprite Icon => icon;
    public int ID => id;
    public string CodeName => codeName;
    public string DisplayName => displayName;
    public virtual string Description => description;
    public bool IsClone { get; private set; }

    public bool HasCategory(Category category)
        => categories.Any(x => x.ID == category.ID);
    public bool HasCategory(string category)
        => categories.Any(x => x == category);

    public virtual object Clone()
    {
        var clone = Instantiate(this);
        clone.IsClone = true;

        return clone;
    }

    public virtual JObject ToJsonObject()
    {
        var root = new JObject();
        root["id"] = id;
        root["codeName"] = codeName;

        return root;
    }

    public virtual void FromJsonObject(JObject jObject)
    {
        id = jObject["id"].Value<int>();
        codeName = jObject["codeName"].Value<string>();
    }
}
