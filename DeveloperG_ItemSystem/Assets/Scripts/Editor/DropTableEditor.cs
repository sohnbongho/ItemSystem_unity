using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using System.Linq;
using System;
using NPOI.SS.Formula.Functions;

[CustomEditor(typeof(DropTable))]
public class DropTableEditor : IdentifiedObjectEditor
{
    private SerializedProperty selectMethodProperty;
    private SerializedProperty itemsProperty;

    private ReorderableList items;
    private DropTable targetAsDropTable;

    protected override void OnEnable()
    {
        base.OnEnable();

        targetAsDropTable = target as DropTable;
        itemsProperty = serializedObject.FindProperty("items");
        selectMethodProperty = serializedObject.FindProperty("selectMethod");

        SetupReorderableList();
    }


    private void SetupReorderableList()
    {
        items = new(serializedObject, itemsProperty);

        items.drawHeaderCallback += (rect) =>
        {
            EditorGUI.LabelField(rect, itemsProperty.displayName);
        };

        items.onAddCallback += (list) =>
        {
            var lastIndex = list.serializedProperty.arraySize++;
            var lastProperty = list.serializedProperty.GetArrayElementAtIndex(lastIndex);

            lastProperty.FindPropertyRelative("maxAmount").intValue = 1;
            lastProperty.FindPropertyRelative("minAmount").intValue = 1;

            var valueProperty = lastProperty.FindPropertyRelative("value");
            var valueType = valueProperty.managedReferenceValue?.GetType();
            if (valueType != null)
                valueProperty.managedReferenceValue = Activator.CreateInstance(valueType);
        };

        items.drawElementCallback += (Rect rect, int index, bool isActive, bool isFocused) =>
        {
            var property = itemsProperty.GetArrayElementAtIndex(index);
            var probabilityProperty = property.FindPropertyRelative("probability");
            var maxAmountProperty = property.FindPropertyRelative("maxAmount");
            var minAmountProperty = property.FindPropertyRelative("minAmount");
            var valueProperty = property.FindPropertyRelative("value");

            rect.height = EditorGUIUtility.singleLineHeight - 2f;

            float probability = 0f;
            if (targetAsDropTable.SelectMethod == DropTableSelectMethod.Unify)
            {
                float totalProbability = CalculateTotalProbability(itemsProperty);
                probability = GetNormalizedProbability(totalProbability, probabilityProperty.floatValue);
            }
            else
                probability = Mathf.Min(probabilityProperty.floatValue, 1f);

            string probabilityText = $"Probability {probability * 100f:0.####}%";
            string valueText = valueProperty.managedReferenceValue?.ToString() ?? "null";

            float maxAmount = maxAmountProperty.intValue;
            float minAmount = minAmountProperty.intValue;
            string amountText = Mathf.Approximately(minAmount, maxAmount) ?
            minAmount.ToString() : $"{minAmountProperty.intValue} - {maxAmountProperty.intValue}";

            string label = $"{index} {probabilityText} / {valueText} / {amountText}";
            property.isExpanded = EditorGUI.Foldout(rect, property.isExpanded, label);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                rect = EditorGUI.IndentedRect(rect);

                rect.y += EditorGUIUtility.singleLineHeight;
                EditorGUI.PropertyField(rect, probabilityProperty);

                rect.y += EditorGUIUtility.singleLineHeight;
                EditorGUI.PropertyField(rect, maxAmountProperty);

                rect.y += EditorGUIUtility.singleLineHeight;
                EditorGUI.PropertyField(rect, minAmountProperty);

                maxAmountProperty.intValue = Mathf.Max(maxAmountProperty.intValue, minAmountProperty.intValue);

                rect.y += EditorGUIUtility.singleLineHeight;
                EditorGUI.PropertyField(rect, valueProperty);

                EditorGUI.indentLevel--;
            }
        };

        items.elementHeightCallback += (index) =>
        {
            var property = itemsProperty.GetArrayElementAtIndex(index);
            return property.isExpanded ? EditorGUI.GetPropertyHeight(property) : EditorGUIUtility.singleLineHeight;
        };
    }

    private float CalculateTotalProbability(SerializedProperty itemsProperty)
    {
        float totalProbability = 0;
        for (int i = 0; i < itemsProperty.arraySize; i++)
        {
            var itemProperty = itemsProperty.GetArrayElementAtIndex(i);
            totalProbability += itemProperty.FindPropertyRelative("probability").floatValue;
        }

        return totalProbability;
    }

    private float GetNormalizedProbability(float totalProbability, float probability)
        => Mathf.Approximately(0f, totalProbability) ? 0f : probability / totalProbability;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        if (DrawFoldoutTitle("Table"))
        {
            EditorGUILayout.PropertyField(selectMethodProperty);

            if (GUILayout.Button("Equalize Probabilities"))
                targetAsDropTable.EqualizeProbabilities();

            EditorGUILayout.Space();

            items.DoLayoutList();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void OnDrawElement(Rect rect, int index, bool isActive, bool isFocused)
    {
        var property = itemsProperty.GetArrayElementAtIndex(index);
        var probabilityProperty = property.FindPropertyRelative("probability");
        var maxAmountProperty = property.FindPropertyRelative("maxAmount");
        var minAmountProperty = property.FindPropertyRelative("minAmount");
        var valueProperty = property.FindPropertyRelative("value");

        rect.height = EditorGUIUtility.singleLineHeight - 2f;
        var totalProbability = CalculateTotalProbability(itemsProperty);

        float probability = targetAsDropTable.SelectMethod == DropTableSelectMethod.Unify ?
        GetNormalizedProbability(totalProbability, probabilityProperty.floatValue) : Mathf.Min(probabilityProperty.floatValue, 1f);

        string probabilityText = $"Probability {probability * 100f:0.####}%";
        string valueText = valueProperty.managedReferenceValue?.ToString() ?? "null";

        float maxAmount = maxAmountProperty.intValue;
        float minAmount = minAmountProperty.intValue;
        string amountText = Mathf.Approximately(minAmount, maxAmount) ?
        minAmount.ToString() : $"{minAmountProperty.intValue} - {maxAmountProperty.intValue}";

        string label = $"{index} {probabilityText} / {valueText} / {amountText}";
        property.isExpanded = EditorGUI.Foldout(rect, property.isExpanded, label);

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;
            rect = EditorGUI.IndentedRect(rect);

            rect.y += EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(rect, probabilityProperty);

            rect.y += EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(rect, maxAmountProperty);

            rect.y += EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(rect, minAmountProperty);

            maxAmountProperty.intValue = Mathf.Max(maxAmountProperty.intValue, minAmountProperty.intValue);

            rect.y += EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(rect, valueProperty);

            EditorGUI.indentLevel--;
        }
    }
}
