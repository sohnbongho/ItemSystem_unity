using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Recipe))]
public class RecipeEditor : IdentifiedObjectEditor
{
    private SerializedProperty amountProperty;
    private SerializedProperty resultSelectorProperty;
    private SerializedProperty ingredientsProperty;

    protected override void OnEnable()
    {
        base.OnEnable();

        resultSelectorProperty = serializedObject.FindProperty("resultSelector");
        amountProperty = serializedObject.FindProperty("amount");
        ingredientsProperty = serializedObject.FindProperty("ingredients");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        if (DrawFoldoutTitle("Result"))
        {
            EditorGUILayout.PropertyField(resultSelectorProperty);

            if (GUILayout.Button("As Infomation"))
            {
                var item = resultSelectorProperty.FindPropertyRelative("item").objectReferenceValue as Item;
                if (item)
                {
                    int selectedLevel = resultSelectorProperty.FindPropertyRelative("level").intValue;
                    int selectedStack = resultSelectorProperty.FindPropertyRelative("stack").intValue;

                    var categoriesProperty = serializedObject.FindProperty("categories");
                    categoriesProperty.arraySize = item.Categories.Count;
                    for (int i = 0; i < categoriesProperty.arraySize; i++)
                        categoriesProperty.GetArrayElementAtIndex(i).objectReferenceValue = item.Categories[i];

                    var codeNameProperty = serializedObject.FindProperty("codeName");
                    string newCodeName = $"{item.CodeName}_LV{selectedLevel}_{selectedStack}";
                    if (!codeNameProperty.stringValue.Contains(newCodeName))
                    {
                        var existingRecipes = IODatabase.StaticSelects<Recipe>(x => x.CodeName.Contains(newCodeName));
                        if (existingRecipes.Length > 0)
                        {
                            var currentIndex = Array.FindIndex(existingRecipes, x => x == target);
                            currentIndex = currentIndex == -1 ? existingRecipes.Length : currentIndex;
                            newCodeName += $"({currentIndex})";
                        }

                        serializedObject.ApplyModifiedProperties();

                        var assetPath = AssetDatabase.GetAssetPath(target);
                        var newName = $"RECIPE_" + newCodeName;
                        var message = AssetDatabase.RenameAsset(assetPath, newName);
                        if (string.IsNullOrEmpty(message))
                        {
                            serializedObject.Update();
                            codeNameProperty.stringValue = newCodeName;
                        }
                    }

                    serializedObject.FindProperty("icon").objectReferenceValue = item.Icon;
                    serializedObject.FindProperty("displayName").stringValue = item.DisplayName;
                }
            }
        }

        if (DrawFoldoutTitle("Ingredient"))
            EditorGUILayout.PropertyField(ingredientsProperty);

        serializedObject.ApplyModifiedProperties();
    }
}
