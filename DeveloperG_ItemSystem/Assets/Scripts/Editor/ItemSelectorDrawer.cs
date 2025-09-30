using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ItemSelector))]
public class ItemSelectorDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var itemProperty = property.FindPropertyRelative("item");
        var levelProperty = property.FindPropertyRelative("level");
        var stackProperty = property.FindPropertyRelative("stack");
        var item = itemProperty.objectReferenceValue as Item;
        
        string foldoutLabel = item == null ? label.text :
            $"{label.text} - Lv.{levelProperty.intValue} {item.CodeName} x {stackProperty.intValue}";

        position.height = EditorGUIUtility.singleLineHeight;
        property.isExpanded = EditorGUI.Foldout(position, property.isExpanded, foldoutLabel);

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;

            position.y += EditorGUIUtility.singleLineHeight;

            if (item?.Icon)
            {
                position.height = EditorGUIUtility.singleLineHeight * 3f;
                var iconRect = EditorGUI.IndentedRect(position);
                iconRect.width = iconRect.height;

                Texture2D iconTexture = AssetPreview.GetAssetPreview(item.Icon);
                if (iconTexture != null)
                    GUI.DrawTexture(iconRect, iconTexture);

                position.width -= iconRect.width + 4f;
                position.x += iconRect.width + 4f;
                position.height = EditorGUIUtility.singleLineHeight;
            }

            position.height -= 2f;

            EditorGUI.PropertyField(position, itemProperty);

            position.y += EditorGUIUtility.singleLineHeight;

            EditorGUI.PropertyField(position, levelProperty);

            int itemMaxLevel = item != null ? item.MaxLevel : 1;
            levelProperty.intValue = Mathf.Clamp(levelProperty.intValue, 1, itemMaxLevel);

            position.y += EditorGUIUtility.singleLineHeight;

            EditorGUI.PropertyField(position, stackProperty);
            stackProperty.intValue = Mathf.Max(stackProperty.intValue, 1);

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return property.isExpanded ?
            (EditorGUIUtility.singleLineHeight * 4f) - 1f :
            EditorGUIUtility.singleLineHeight;
    }
}
