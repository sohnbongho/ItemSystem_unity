using UnityEngine;

public class Merchant : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Catalogue catalogue;
    [SerializeField]
    private float rangeToInteract = 10f;

    private void Awake()
    {
        catalogue = catalogue.Clone() as Catalogue;
    }

    public bool CanInteract(Entity interactor)
    {
        float sqrDistance = (interactor.transform.position - transform.position).sqrMagnitude;
        return sqrDistance <= rangeToInteract * rangeToInteract;
    }

    public void Interact(Entity interactor)
    {
        CatalogueView.Instance.Show(catalogue, interactor);
    }
}
