using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Catalogue))]
public class CatalogueEditor : IdentifiedObjectEditor
{
    private SerializedProperty merchandisesProperty;

    protected override void OnEnable()
    {
        base.OnEnable();

        merchandisesProperty = serializedObject.FindProperty("merchandises");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        if (DrawFoldoutTitle("Merchandise"))
            EditorGUILayout.PropertyField(merchandisesProperty);

        serializedObject.ApplyModifiedProperties();
    }
}
