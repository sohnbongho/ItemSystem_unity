using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyView : MonoBehaviour
{
    [SerializeField]
    private Currency viewingCurrency;

    [Header("UI")]
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI valueText;

    void Start()
    {
        var playerEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<Entity>();
        var inventory = playerEntity.Inventory;
        inventory.onCurrencyAmountChanged += OnPlayerCurrencyAmountChanged;

        iconImage.sprite = viewingCurrency.Icon;
        OnPlayerCurrencyAmountChanged(inventory, viewingCurrency, inventory.GetAmount(viewingCurrency), 0);
    }

    private void OnPlayerCurrencyAmountChanged(Inventory inventory, Currency currency, int currentAmount, int prevAmount)
    {
        if (currency.ID != viewingCurrency.ID)
            return;
        
        valueText.text = currentAmount.ToString("n0");
    }
}
