using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    public void Interact(Entity interactor);
    public bool CanInteract(Entity interactor);
}
