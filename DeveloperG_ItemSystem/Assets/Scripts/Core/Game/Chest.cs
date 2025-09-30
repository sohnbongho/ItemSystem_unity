using UnityEngine;

public class Chest : LootBox
{
    [Header("Chest")]
    [SerializeField]
    private RPGEntity boss;
    [SerializeField]
    private Animator animator;

    public override bool CanInteract(Entity interactor)
        => base.CanInteract(interactor) && boss.IsDead;

    public override void Interact(Entity interactor)
    {
        base.Interact(interactor);
        animator.SetTrigger("open");
    }
}
