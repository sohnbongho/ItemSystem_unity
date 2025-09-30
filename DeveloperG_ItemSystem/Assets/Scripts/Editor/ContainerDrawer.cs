using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Container<>), true)]
public class ContainerDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var itemProperty = property.FindPropertyRelative("item");
        var amountProperty = property.FindPropertyRelative("amount");
        var item = itemProperty.objectReferenceValue as IdentifiedObject;

        string foldoutText = item && !string.IsNullOrEmpty(item.CodeName) ?
            $"{label.text} - {item.CodeName} x {amountProperty.intValue}" : label.text;

        position.height = EditorGUIUtility.singleLineHeight;
        property.isExpanded = EditorGUI.Foldout(position, property.isExpanded, foldoutText);

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;

            position.y += EditorGUIUtility.singleLineHeight;
            position.height = EditorGUIUtility.singleLineHeight * 2f;

            if (item?.Icon)
            {
                float iconWidth = position.height;
                var iconRect = EditorGUI.IndentedRect(position);
                iconRect.width = iconRect.height = iconWidth;

                Texture2D iconTexture = AssetPreview.GetAssetPreview(item.Icon);
                GUI.DrawTexture(iconRect, iconTexture);

                position.width -= iconWidth + 4f;
                position.x += iconWidth + 4f;
            }

            position.height = EditorGUIUtility.singleLineHeight;
            position.height -= 1f;

            EditorGUI.PropertyField(position, itemProperty);

            position.y += EditorGUIUtility.singleLineHeight + 1f;

            EditorGUI.PropertyField(position, amountProperty);

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return property.isExpanded ?
            (EditorGUIUtility.singleLineHeight * 3f) + 2f :
            EditorGUIUtility.singleLineHeight;
    }
}
