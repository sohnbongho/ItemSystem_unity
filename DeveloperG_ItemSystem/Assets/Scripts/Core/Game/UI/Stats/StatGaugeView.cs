using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatGaugeView : MonoBehaviour
{
    [SerializeField]
    private Image fiilImage;
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI valueText;

    private Stat viewingStat;

    public Stat ViewingStat
    {
        get => viewingStat;
        set
        {
            if (viewingStat == value)
                return;

            if (viewingStat != null)
            {
                viewingStat.onValueChanged -= OnStatValueChanged;
                viewingStat.onMaxValueChanged -= OnStatMaxValueChanged;
            }

            viewingStat = value;
            viewingStat.onValueChanged += OnStatValueChanged;
            viewingStat.onMaxValueChanged += OnStatMaxValueChanged;

            iconImage.sprite = viewingStat.Icon;
            UpdateInfo(viewingStat);
        }
    }

    private void OnDestroy()
    {
        if (viewingStat != null)
        {
            viewingStat.onValueChanged -= OnStatValueChanged;
            viewingStat.onMaxValueChanged -= OnStatMaxValueChanged;
        }
    }

    private void UpdateInfo(Stat stat)
    {
        if (fiilImage == null)
            return;

        valueText.text = $"{stat.Value} / {stat.MaxValue}";
        fiilImage.fillAmount = stat.Value / stat.MaxValue;
    }

    private void OnStatValueChanged(Stat stat, float currentValue, float prevValue)
        => UpdateInfo(stat);

    private void OnStatMaxValueChanged(Stat stat, float currentValue, float prevValue)
        => UpdateInfo(stat);
}
