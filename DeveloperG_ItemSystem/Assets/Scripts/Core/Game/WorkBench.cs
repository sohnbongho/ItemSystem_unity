using System.Collections.Generic;
using UnityEngine;

public class WorkBench : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Category[] recipeCategories;

    private Dictionary<Category, List<Recipe>> receipesByCategory = new();

    public Category[] RecipeCategories => recipeCategories;

    private void Start()
    {
        foreach (var recipeCategory in recipeCategories)
        {
            var findedRecipes = IODatabase.StaticSelects<Recipe>(x => x.HasCategory(recipeCategory));
            var items = new List<Recipe>(findedRecipes);
            receipesByCategory[recipeCategory] = items;
        }
    }

    public IReadOnlyList<Recipe> GetRecipes(Category category)
        => receipesByCategory[category];

    public Item Make(Entity interactor, Recipe recipe)
    {
        Debug.Assert(recipe.CanMix(interactor));
        return recipe.Mix(interactor);
    }

    public bool CanInteract(Entity interactor)
        => true;

    public void Interact(Entity interactor)
    {
        WorkBenchView.Instance.Show(this, interactor);
    }
}
