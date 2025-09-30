using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float speed;

    public Entity Owner { get; private set; }
    public Entity Target { get; private set; }
    public float Damage { get; set; }

    private void LateUpdate()
    {
        var distance = Target.transform.position - transform.position;
        distance.y = 0f;

        var direction = distance.normalized;
        transform.rotation = Quaternion.LookRotation(direction);
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);

        if (distance.sqrMagnitude <= 0.1f)
        {
            Target.TakeDamage(Owner, this, Damage);
            Destroy(gameObject);
        }
    }

    public void Setup(Entity owner, Entity target, float damage, float speed)
    {
        Owner = owner;
        Target = target;
        Damage = damage;
        this.speed = speed;
    }
}
