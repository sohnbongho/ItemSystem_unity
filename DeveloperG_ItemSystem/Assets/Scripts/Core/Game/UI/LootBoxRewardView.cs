using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LootBoxRewardView : MonoBehaviour
{
    [SerializeField]
    private Image rewardIconImage;
    [SerializeField]
    private TextMeshProUGUI rewardDescriptionText;

    private LootBox viewingLootBox;
    private IdentifiedObject viewingReward;
    
    public IdentifiedObject ViewingReward
    {
        get => viewingReward;
        private set
        {
            if (viewingReward == value)
                return;

            viewingReward = value;
            rewardIconImage.sprite = viewingReward.Icon;

            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (viewingReward is Item viewingItem)
        {
            rewardDescriptionText.text = $"{viewingItem.DisplayName}x{viewingItem.Stack}";
            rewardDescriptionText.color = viewingItem.Rarity.Color;
        }
        else if (viewingReward is Currency viewingCurrency)
        {
            rewardDescriptionText.text = $"{viewingCurrency.DisplayName}x{viewingCurrency.Amount}";
            rewardDescriptionText.color = Color.white;
        }
    }

    public void Show(LootBox lootBox, IdentifiedObject reward)
    {
        viewingLootBox = lootBox;
        ViewingReward = reward;
    }

    public void GiveReward()
    {
        bool isAllRewardGived = viewingLootBox.Give(viewingReward);
        if (isAllRewardGived)
            gameObject.SetActive(false);
        else
            UpdateText();
    }
}
