using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private RPGEntity playerEntity;
    private NavMeshAgent agent;
    private GameObject entityView;

    private void Awake()
    {
        playerEntity = GetComponent<RPGEntity>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        (playerEntity.Stats as RPGStats).HP.onValueMin += OnHPValueMin;

        entityView = GameObject.FindGameObjectWithTag("Entity View");
        entityView.SetActive(false);
    }

    void Update()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                var ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                if (Physics.Raycast(ray, out var hitInfo, Mathf.Infinity))
                {
                    var interactable = hitInfo.transform.GetComponent<IInteractable>();
                    if (interactable != null && interactable.CanInteract(playerEntity))
                        interactable.Interact(playerEntity);

                    var hitEntity = hitInfo.transform.GetComponent<RPGEntity>();
                    if (hitEntity && !hitEntity.IsDead)
                        EntityHUD.Instance.Show(hitEntity);
                }
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                var ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                if (Physics.Raycast(ray, out var hitInfo, Mathf.Infinity))
                {
                    var otherEntity = hitInfo.transform.GetComponent<RPGEntity>();
                    if (otherEntity && playerEntity != otherEntity && !otherEntity.IsDead)
                        playerEntity.AttackTo(otherEntity);
                    else
                    {
                        playerEntity.CancelAttack();
                        agent.destination = hitInfo.point;
                    }
                }
            }
        }

        if (Keyboard.current[Key.I].wasPressedThisFrame)
            entityView.SetActive(!entityView.activeSelf);
    }

    private void OnHPValueMin(Stat stat, float currentValue, float prevValue)
    {
        enabled = false;
    }
}
