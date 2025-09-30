using System.Collections;
using UnityEngine;

[System.Serializable]
public class HealOverTimeAction : ItemUseAction
{
    [SerializeField]
    private float value;
    [SerializeField]
    private int count;
    [SerializeField]
    private float cycle;
    [SerializeField]
    private GameObject healEffect;

    public override void Use(Item item, Entity user)
    {
        user.StartCoroutine(HealCoroutine(user));
    }

    private IEnumerator HealCoroutine(Entity user)
    {
        for (int i = 0; i < count; i++)
        {
            if ((user as RPGEntity).IsDead)
                break;

            (user.Stats as RPGStats).HP.DefaultValue += value;
            GameObject.Instantiate(healEffect, user.transform);

            yield return new WaitForSeconds(cycle);
        }
    }

    public override object Clone()
        => new HealOverTimeAction() { value = value, count = count, cycle = cycle };
}
