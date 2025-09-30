using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeIngredientView : MonoBehaviour
{
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI displayNameText;
    [SerializeField]
    private TextMeshProUGUI amountText;

    public void Show(ItemSelector ingredient, Entity interactor)
    {
        iconImage.sprite = ingredient.Item.Icon;
        displayNameText.text = ingredient.Item.DisplayName;

        var stack = interactor.Inventory.GetTotalStack(ingredient.Item, ingredient.Level);
        amountText.text = $"X{ingredient.Stack}({stack})";
        amountText.color = stack >= ingredient.Stack ? Color.white : Color.red;
    }
}