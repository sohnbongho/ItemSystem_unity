using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MerchandiseView : MonoBehaviour
{
    [SerializeField]
    private Image itemIconImage;
    [SerializeField]
    private TextMeshProUGUI displayNameText;
    [SerializeField]
    private TextMeshProUGUI stackText;
    [SerializeField]
    private Image priceIconImage;
    [SerializeField]
    private TextMeshProUGUI priceText;
    [SerializeField]
    private Button buyButton;

    private Catalogue catalogue;
    private int index;
    private Merchandise merchandise;
    private Entity interactor;

    private void Awake()
    {
        buyButton.onClick.AddListener(OnBuyButtonClicked);
    }

    public void Show(Catalogue catalogue, int index, Entity interactor)
    {
        this.catalogue = catalogue;
        this.index = index;
        this.interactor = interactor;
        merchandise = catalogue.Merchandises[index];

        var item = merchandise.ItemSelector.Item;
        itemIconImage.sprite = item.Icon;
        displayNameText.text = item.DisplayName;
        priceIconImage.sprite = merchandise.Price.Icon;
        priceText.text = "X" + merchandise.Price.GetValue(interactor).ToString();

        stackText.gameObject.SetActive(!merchandise.IsInfiniteStock);

        UpdateViewState();
    }

    private void UpdateViewState()
    {
        if (stackText.gameObject.activeSelf)
        {
            stackText.text = "X" + merchandise.RemainStock.ToString();
            stackText.color = merchandise.RemainStock == 0 ? Color.red : Color.white;
        }

        buyButton.gameObject.SetActive(catalogue.IsBuyable(index, interactor));
    }

    private void OnBuyButtonClicked()
    {
        catalogue.SellTo(index, interactor);
        UpdateViewState();
    }
}
