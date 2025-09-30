using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class RPGEntity : Entity
{
    [Header("Settings")]
    [SerializeField]
    private Category weaponSlotCategory;

    private NavMeshAgent agent;
    private RuntimeAnimatorController defaultAnimatorController;

    public RuntimeAnimatorController RuntimeAnimatorController
    {
        get => Animator.runtimeAnimatorController;
        set => Animator.runtimeAnimatorController = value == null ? defaultAnimatorController : value;
    }
    public RPGEntity Target { get; set; }
    public bool IsDead => Mathf.Approximately((Stats as RPGStats).HP.Value, 0f);

    [Header("Event"), Space]
    public UnityEvent<Entity> onDead;

    protected override void Awake()
    {
        base.Awake();

        defaultAnimatorController = Animator.runtimeAnimatorController;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        (Stats as RPGStats).HP.onValueMin += OnHPValueMin;
    }

    public override void TakeDamage(Entity Instigator, object causer, float damage)
    {
        if (IsDead)
            return;

        var stats = Stats as RPGStats;
        damage *= (100 / (100 + stats.Defense.Value));
        stats.HP.DefaultValue -= damage;

        if (!IsDead)
            Animator.SetTrigger("hit");
    }

    public void AttackTo(RPGEntity entity)
    {
        Target = entity;

        CancelAttack();
        StartCoroutine("UpdateAttack");
    }

    public void AttackToTarget()
    {
        var weapon = GetEquipmentSlots(weaponSlotCategory)[0].SpawnedItemObject as Weapon;
        if (weapon)
            weapon.AttackTo(Target);
        else
            Target.TakeDamage(this, this, (Stats as RPGStats).Damage.Value);
    }

    public void CancelAttack()
    {
        Animator.SetBool("isAttacking", false);
        StopCoroutine("UpdateAttack");
    }

    private IEnumerator UpdateAttack()
    {
        var stats = Stats as RPGStats;
        var targetAgent = Target.GetComponent<NavMeshAgent>();

        while (true)
        {
            var sqrAttackRange = stats.AttackRange.Value + (agent.radius + targetAgent.radius);
            sqrAttackRange *= sqrAttackRange;
            var sqrDistance = (Target.transform.position - transform.position).sqrMagnitude;
            if (sqrDistance > sqrAttackRange)
            {
                Animator.SetBool("isAttacking", false);
                agent.destination = Target.transform.position;
                yield return null;
            }
            else
            {
                agent.ResetPath();
                agent.velocity = Vector3.zero;

                agent.transform.LookAt(Target.transform);

                Animator.SetBool("isAttacking", true);

                yield return new WaitForSeconds(1f / stats.AttackSpeed.Value);
            }

            if (Target.IsDead)      
                break;
        }

        Animator.SetBool("isAttacking", false);
    }

    private void OnHPValueMin(Stat stat, float currentValue, float prevValue)
        => onDead.Invoke(this);
}
