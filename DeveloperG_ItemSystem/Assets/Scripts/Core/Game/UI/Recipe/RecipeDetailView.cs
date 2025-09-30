using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecipeDetailView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private RectTransform content;
    [SerializeField]
    private ScrollRect scroller;
    [SerializeField]
    private ItemView itemView;

    [Header("Prefab")]
    [SerializeField]
    private RecipeIngredientView ingredientView;

    private Item resultItem;
    private List<RecipeIngredientView> ingredientViews = new();
    private Entity interactor;

    public Recipe ShowingRecipe { get; private set; }

    private void OnDisable()
    {
        ShowingRecipe = null;
        Destroy(resultItem);
    }

    private void CreateIngredientView()
    {
        var clone = Instantiate(ingredientView.gameObject, content).GetComponent<RecipeIngredientView>();
        ingredientViews.Add(clone);
    }

    public void Show(Recipe recipe, Entity interactor)
    {
        if (resultItem)
            Destroy(resultItem);

        ShowingRecipe = recipe;

        resultItem = recipe.ResultSelector.Create(interactor);
        itemView.Show(resultItem, StatView.ValueOption.RandomValue);

        while (ingredientViews.Count < recipe.Ingredients.Count)
            CreateIngredientView();

        for (int i = 0; i < ingredientViews.Count; i++)
        {
            var ingredientView = ingredientViews[i];
            ingredientView.gameObject.SetActive(i < recipe.Ingredients.Count);
            if (ingredientView.gameObject.activeSelf)
                ingredientView.Show(recipe.Ingredients[i], interactor);
        }

        content.gameObject.SetActive(true);

        scroller.verticalNormalizedPosition = 1f;
    }

    public void Hide()
    {
        content.gameObject.SetActive(false);
    }
}
