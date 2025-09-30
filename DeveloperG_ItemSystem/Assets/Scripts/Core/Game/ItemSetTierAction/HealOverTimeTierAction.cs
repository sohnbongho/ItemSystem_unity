using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class HealOverTimeTierAction : ItemSetAction
{
    [SerializeField]
    private float value;
    [SerializeField]
    private float cycle;
    [SerializeField]
    private GameObject effect; 

    private Dictionary<Entity, Coroutine> coroutines = new();

    public override string Description => $"{cycle}초마다 <color=green>{value}</color>의 체력을 회복합니다.";

    public override void Apply(ItemSet itemSet, Entity entity)
    {
        coroutines[entity] = entity.StartCoroutine(HealCoroutine(entity));
    }

    public override void Release(ItemSet itemSet, Entity entity)
    {
        entity.StopCoroutine(coroutines[entity]);
        coroutines.Remove(entity);
    }

    private IEnumerator HealCoroutine(Entity entity)
    {
        while (true)
        {
            (entity.Stats as RPGStats).HP.DefaultValue += value;
            GameObject.Instantiate(effect, entity.transform);
            yield return new WaitForSeconds(cycle);
        }
    }
}
