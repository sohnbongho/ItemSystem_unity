using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemView : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField]
    private StatView statView;

    [Header("UI")]
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI displayNameText;
    [SerializeField]
    private TextMeshProUGUI categoryText;
    [SerializeField]
    private TextMeshProUGUI descriptionText;
    [SerializeField]
    private RectTransform statGroup;

    private List<StatView> statViews = new();

    public Item ShowingItem { get; protected set; }

    private void CreateStatView()
    {
        var newStatView = Instantiate(statView.gameObject, statGroup).GetComponent<StatView>();
        statViews.Add(newStatView);
    }

    public virtual void Show(Item item, StatView.ValueOption statValueOption)
    {
        ShowingItem = item;

        iconImage.sprite = item.Icon;

        displayNameText.text = item.DisplayName;
        if (item.Level > 1)
            displayNameText.text += $" +{item.Level - 1}";
        displayNameText.color = item.Rarity.Color;

        categoryText.text = $"{item.Rarity.DisplayName} {item.Categories[0].DisplayName}";
        categoryText.color = item.Rarity.Color;

        descriptionText.text = item.Description;

        while (statViews.Count < item.EquipBonusStats.Count)
            CreateStatView();

        var bonusStats = item.EquipBonusStats;
        for (int i = 0; i < statViews.Count; i++)
        {
            var statView = statViews[i];

            statView.gameObject.SetActive(i < bonusStats.Count);
            if (statView.gameObject.activeSelf)
                statViews[i].Show(item, item.EquipBonusStats[i], statValueOption);
        }

        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        ShowingItem = null;
        gameObject.SetActive(false);
    }
}
