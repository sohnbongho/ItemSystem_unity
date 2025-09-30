using System.Collections;
using UnityEngine;

[System.Serializable]
public class DelayedSuicideAction : ItemEquipAction
{
    [SerializeField]
    private float delaySeconds;

    private Coroutine coroutine;

    public override void Equip(Item item, Entity wearer)
    {
        coroutine = wearer.StartCoroutine(Suicide(item, wearer));
    }

    public override void Unequip(Item item, Entity wearer)
    {
        if (coroutine != null)
            wearer.StopCoroutine(coroutine);
    }

    private IEnumerator Suicide(Item item, Entity target)
    {
        yield return new WaitForSeconds(delaySeconds);
        target.TakeDamage(target, item, float.MaxValue);
    }

    public override object Clone()
        => new DelayedSuicideAction() { delaySeconds = delaySeconds };
}
