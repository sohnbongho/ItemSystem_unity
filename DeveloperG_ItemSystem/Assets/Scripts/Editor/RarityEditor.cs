using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Rarity))]
public class RarityEditor : IdentifiedObjectEditor
{
    private SerializedProperty colorProperty;

    protected override void OnEnable()
    {
        base.OnEnable();

        colorProperty = serializedObject.FindProperty("color");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        if (DrawFoldoutTitle("Setting"))
            EditorGUILayout.PropertyField(colorProperty);

        serializedObject.ApplyModifiedProperties();
    }
}
