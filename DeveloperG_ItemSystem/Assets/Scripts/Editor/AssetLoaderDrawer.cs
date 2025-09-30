using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(AssetLoader<>), true)]
public class AssetLoaderDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        position = EditorGUI.PrefixLabel(position, label);

        float emptyLabelSize = 15f;
        position.width += emptyLabelSize * 2f;

        var resourcePathProperty = property.FindPropertyRelative("path");
        if (resourcePathProperty.enumValueIndex == -1)
            resourcePathProperty.enumValueIndex = 0;

        var pathRect = new Rect(position.x - emptyLabelSize, position.y, (position.width * 0.15f) - 2f, position.height);
        var selectedPath = EditorGUI.EnumPopup(pathRect, GUIContent.none, (AssetLoaderPath)resourcePathProperty.enumValueIndex);
        resourcePathProperty.enumValueIndex = Convert.ToInt32(selectedPath);

        float assetPosX = position.x + pathRect.width - (emptyLabelSize * 2f) + 2f;
        var assetRect = new Rect(assetPosX, position.y, (position.width * 0.85f), position.height);
        var fieldName = (AssetLoaderPath)selectedPath == AssetLoaderPath.Local ? "asset" : "assetReference";
        EditorGUI.PropertyField(assetRect, property.FindPropertyRelative(fieldName), GUIContent.none);

        EditorGUI.EndProperty();
    }
}
