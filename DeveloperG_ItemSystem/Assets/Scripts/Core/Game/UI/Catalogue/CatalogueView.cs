using System.Collections.Generic;
using UnityEngine;

public class CatalogueView : MonoSingleton<CatalogueView>
{
    [Header("UI")]
    [SerializeField]
    private RectTransform content;

    [Header("Prefab")]
    [SerializeField]
    private MerchandiseView merchandiseView;

    private List<MerchandiseView> merchandiseViews = new();
    private Catalogue catalogue;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Show(Catalogue catalogue, Entity interactor)
    {
        if (this.catalogue == catalogue)
            return;

        this.catalogue = catalogue;

        while (merchandiseViews.Count < catalogue.Count)
            CreateMerchandiseView();

        for (int i = 0; i < catalogue.Count; i++)
        {
            var merchandiseView = merchandiseViews[i];
            merchandiseView.gameObject.SetActive(i < catalogue.Count);
            if (merchandiseView.gameObject.activeSelf)
                merchandiseView.Show(catalogue, i, interactor);
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        catalogue = null;
        gameObject.SetActive(false);
    }

    private void CreateMerchandiseView()
    {
        var clone = Instantiate(merchandiseView.gameObject, content).GetComponent<MerchandiseView>();
        merchandiseViews.Add(clone);
    }
}
