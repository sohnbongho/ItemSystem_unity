using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ItemSet))]
public class ItemSetEditor : IdentifiedObjectEditor
{
    private SerializedProperty itemsProperty;
    private SerializedProperty tiersProperty;

    protected override void OnEnable()
    {
        base.OnEnable();

        itemsProperty = serializedObject.FindProperty("items");
        tiersProperty = serializedObject.FindProperty("tiers");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        if (DrawFoldoutTitle("Item"))
            EditorGUILayout.PropertyField(itemsProperty);

        if (DrawFoldoutTitle("Tier"))
            EditorGUILayout.PropertyField(tiersProperty);

        serializedObject.ApplyModifiedProperties();
    }
}
