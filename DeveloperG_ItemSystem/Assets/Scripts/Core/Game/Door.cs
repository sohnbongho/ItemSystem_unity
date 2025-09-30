using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Item key;

    private Animator animator;
    private bool isOpened;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public bool CanInteract(Entity interactor)
        => !isOpened && interactor.Inventory.HasItem(key);

    public void Interact(Entity interactor)
    {
        interactor.Inventory.AddItem(key, -1);

        animator.SetTrigger("open");
        isOpened = true;
    }
}
