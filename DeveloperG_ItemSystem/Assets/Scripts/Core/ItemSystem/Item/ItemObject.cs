using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    public Item ItemInfo { get; private set; }
    public bool IsLinkingItemLifeWithObject { get; private set; }
    public Entity Owner => ItemInfo.Owner;

    protected virtual void OnDestroy()
    {
        if (IsLinkingItemLifeWithObject)
            Destroy(ItemInfo);
    }

    public virtual void Setup(Item itemInfo, bool isLinkingItemLifeWithObject)
    {
        ItemInfo = itemInfo;
        IsLinkingItemLifeWithObject = isLinkingItemLifeWithObject;
    }
}
