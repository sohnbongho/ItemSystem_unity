using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatView : MonoBehaviour
{
    public enum ValueOption { Value, RandomValue }

    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI displayNameText;
    [SerializeField]
    private TextMeshProUGUI valueText;

    private Stat viewingStat;

    public void Show(Stat stat)
    {
        if (viewingStat == stat)
            return;

        if (viewingStat != null)
            viewingStat.onValueChanged -= OnStatValueChanged;

        viewingStat = stat;
        viewingStat.onValueChanged += OnStatValueChanged;

        iconImage.sprite = viewingStat.Icon;
        displayNameText.text = viewingStat.DisplayName;
        valueText.text = viewingStat.Value.ToString();
    }

    public void Show(Item item, ItemBonusStat bonusStat, ValueOption option)
    {
        var stat = bonusStat.Stat;
        iconImage.sprite = stat.Icon;
        displayNameText.text = stat.DisplayName;

        if (option == ValueOption.Value)
            valueText.text = bonusStat.GetValue(item).ToString();
        else
        {
            float maxDefaultValue = bonusStat.MaxDefaultValue;
            float minDefaultValue = bonusStat.MinDefaultValue;
            if (Mathf.Approximately(maxDefaultValue, minDefaultValue))
                valueText.text = minDefaultValue.ToString();
            else
                valueText.text = $"{minDefaultValue}-{maxDefaultValue}";
        }
    }

    public void Show(ItemSetBonusStat bonusStat, Color color)
    {
        var stat = bonusStat.Stat;
        iconImage.sprite = stat.Icon;
        iconImage.color = color;
        displayNameText.text = stat.DisplayName;
        displayNameText.color = color;

        if (bonusStat.IsBonusScale)
            valueText.text = $"{(bonusStat.Value * 100f)}%";
        else
            valueText.text = bonusStat.Value.ToString();

        valueText.color = color;
    }

    private void OnStatValueChanged(Stat stat, float currentValue, float prevValue)
        => valueText.text = currentValue.ToString();
}