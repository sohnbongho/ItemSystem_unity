using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Currency))]
public class CurrencyEditor : IdentifiedObjectEditor
{
    private SerializedProperty maxAmountProperty;

    protected override void OnEnable()
    {
        base.OnEnable();

        maxAmountProperty = serializedObject.FindProperty("maxAmount");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        EditorGUILayout.BeginHorizontal();
        {
            EditorGUILayout.PropertyField(maxAmountProperty);

            if (GUILayout.Button("ToMax", GUILayout.Width(50f)))
            {
                maxAmountProperty.intValue = int.MaxValue;
                GUI.FocusControl(null);
            }
        }
        EditorGUILayout.EndHorizontal();

        serializedObject.ApplyModifiedProperties();
    }
}
