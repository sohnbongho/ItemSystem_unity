using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecipeListView : MonoBehaviour
{
    #region Event
    public delegate void RecipeViewClickedHandler(RecipeTitleView recipe);
    #endregion

    [Header("UI")]
    [SerializeField]
    private RectTransform content;

    [Header("Prefab")]
    [SerializeField]
    private RecipeTitleView recipeTitleView;

    private List<RecipeTitleView> recipeTitleViews = new();
    private List<Recipe> recipes = new();

    public event RecipeViewClickedHandler onRecipeViewClicked;

    private void CreateTitleView()
    {
        var clone = Instantiate(recipeTitleView.gameObject, content).GetComponent<RecipeTitleView>();
        clone.GetComponent<Button>().onClick.AddListener(() => OnRecipeTitleViewClicked(clone));

        recipeTitleViews.Add(clone);
    }

    public void Show(IReadOnlyList<Recipe> recipes)
    {
        while (recipeTitleViews.Count < recipes.Count)
            CreateTitleView();

        for (int i = 0; i < recipeTitleViews.Count; i++)
        {
            var recipeTitleView = recipeTitleViews[i];
            recipeTitleView.gameObject.SetActive(i < recipes.Count);
            if (recipeTitleView.gameObject.activeSelf)
                recipeTitleView.Target = recipes[i];
        }
    }

    private void OnRecipeTitleViewClicked(RecipeTitleView recipeTitleView)
        => onRecipeViewClicked?.Invoke(recipeTitleView);
}
