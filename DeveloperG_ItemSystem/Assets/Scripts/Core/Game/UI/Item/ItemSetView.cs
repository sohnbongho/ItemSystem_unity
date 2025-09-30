using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSetView : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField]
    private TextMeshProUGUI itemSetViewText;
    [SerializeField]
    private StatView statView;

    [Header("UI")]
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI displayNameText;
    [SerializeField]
    private TextMeshProUGUI descriptionText;
    [SerializeField]
    private TextMeshProUGUI equippedCountText;
    [SerializeField]
    private RectTransform setItemNameGroup;
    [SerializeField]
    private RectTransform itemSetStatGroup;

    private List<TextMeshProUGUI> setItemNameTexts = new();
    private List<TextMeshProUGUI> tierTexts = new();
    private List<StatView> statViews = new();
    private List<TextMeshProUGUI> actionTexts = new();

    public void Show(ItemSet itemSet, Entity entity)
    {
        iconImage.sprite = itemSet.Icon;
        displayNameText.text = itemSet.DisplayName;
        descriptionText.text = itemSet.Description;
        equippedCountText.text = $"{itemSet.CountEquippedSetItems(entity).ToString()} / {itemSet.ItemCount}";
        equippedCountText.color = Color.green;

        while (setItemNameTexts.Count < itemSet.Items.Count)
            CreateText(ref setItemNameTexts, setItemNameGroup);

        for (int i = 0; i < setItemNameTexts.Count; i++)
        {
            var setItemNameText = setItemNameTexts[i];
            
            if (i < itemSet.ItemCount)
            {
                var item = itemSet.Items[i];
                bool isEquipped = entity.EquipmentSlots.Any(x => x.IsFull && x.EquippedItem.ID == item.ID);

                setItemNameText.text = item.DisplayName;
                setItemNameText.color = isEquipped ? Color.green : Color.gray;
                setItemNameText.gameObject.SetActive(true);
            }
            else
                setItemNameText.gameObject.SetActive(false);
        }

        while (tierTexts.Count < itemSet.TierCount)
            CreateText(ref tierTexts, itemSetStatGroup);

        int totalBonusStats = itemSet.Tiers.Sum(x => x.BonusStats.Count);
        while (statViews.Count < totalBonusStats)
            CreateStatView();

        int totalActions = itemSet.Tiers.Sum(x => x.Actions.Count);
        while (actionTexts.Count < totalActions)
            CreateText(ref actionTexts, itemSetStatGroup);

        int maxApplicableTier = itemSet.GetMaxApplicableTier(entity);
        int statViewIndex = 0;
        int actionTextIndex = 0;

        for (int i = 0; i < itemSet.TierCount; i++)
        {
            var tier = itemSet.Tiers[i];
            Color textColor = i <= maxApplicableTier ? Color.white : Color.gray;

            var tierText = tierTexts[i];
            tierText.text = $"({tier.NeedEquippedCount}) 세트 효과";
            tierText.color = textColor;
            tierText.transform.SetAsLastSibling();
            tierText.gameObject.SetActive(true);

            foreach (var bonusStat in tier.BonusStats)
            {
                var statView = statViews[statViewIndex++];
                statView.Show(bonusStat, textColor);
                statView.transform.SetAsLastSibling();
                statView.gameObject.SetActive(true);
            }

            foreach(var action in tier.Actions)
            {
                var actionText = actionTexts[actionTextIndex++];
                actionText.text = "- " + action.Description;
                actionText.color = textColor;
                actionText.transform.SetAsLastSibling();
                actionText.gameObject.SetActive(true);
            }
        }

        SetActives(tierTexts, itemSet.TierCount, tierTexts.Count - itemSet.TierCount, false);
        SetActives(statViews, statViewIndex, statViews.Count - statViewIndex, false);
        SetActives(actionTexts, actionTextIndex, actionTexts.Count - actionTextIndex, false);

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void CreateText(ref List<TextMeshProUGUI> texts, RectTransform group)
    {
        var clone = Instantiate(itemSetViewText.gameObject, group).GetComponent<TextMeshProUGUI>();
        clone.gameObject.SetActive(false);
        texts.Add(clone);
    }

    private void CreateStatView()
    {
        var clone = Instantiate(statView.gameObject, itemSetStatGroup).GetComponent<StatView>();
        clone.gameObject.SetActive(false);
        statViews.Add(clone);
    }

    private void SetActives<T>(IReadOnlyList<T> list, int start, int length, bool isOn) where T : MonoBehaviour
    {
        for (int i = start; i < start + length; i++)
            list[i].gameObject.SetActive(false);
    }
}
