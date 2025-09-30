using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WorkBenchView : MonoSingleton<WorkBenchView>
{
    [Header("UI")]
    [SerializeField]
    private RecipeListView recipeListView;
    [SerializeField]
    private RecipeDetailView recipeDetailView;
    [SerializeField]
    private Button craftButton;

    private List<Recipe> recipes = new();
    private Entity interactor;

    private void Start()
    {
        recipeListView.onRecipeViewClicked += OnRecipeViewClicked;

        craftButton.onClick.AddListener(CraftItem);
        craftButton.gameObject.SetActive(false);

        Hide();
    }

    public void Show(WorkBench workBench, Entity interactor)
    {
        this.interactor = interactor;

        foreach (var recipeCategory in workBench.RecipeCategories)
            recipes.AddRange(workBench.GetRecipes(recipeCategory));

        recipeListView.Show(recipes);

        recipes.Clear();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        recipeDetailView.Hide();
    }

    private void CraftItem()
    {
        var recipe = recipeDetailView.ShowingRecipe;
        var resultItem = recipe.Mix(interactor);
        interactor.Inventory.Store(resultItem);

        recipeDetailView.Show(recipe, interactor);

        UpdateCraftButtonState();
    }

    private void UpdateCraftButtonState()
    {
        var recipe = recipeDetailView.ShowingRecipe;

        if (interactor == null || recipe == null)
            craftButton.gameObject.SetActive(false);
        else
        {
            bool canMix = recipe.CanMix(interactor);
            craftButton.gameObject.SetActive(canMix);
        }
    }

    private void OnRecipeViewClicked(RecipeTitleView recipeTitleView)
    {
        var recipe = recipeTitleView.Target;

        recipeDetailView.Show(recipe, interactor);

        UpdateCraftButtonState();
    }
}
