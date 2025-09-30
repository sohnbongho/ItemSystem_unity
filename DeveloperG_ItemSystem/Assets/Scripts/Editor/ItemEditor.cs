using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Item))]
public class ItemEditor : IdentifiedObjectEditor
{
    private SerializedProperty maxStackProperty;
    private SerializedProperty isDeletableProperty;
    private SerializedProperty isAllowLevelExceedDatasProperty;
    private SerializedProperty maxLevelProperty;
    private SerializedProperty itemDatasProperty;

    protected override void OnEnable()
    {
        base.OnEnable();

        maxStackProperty = serializedObject.FindProperty("maxStack");
        isDeletableProperty = serializedObject.FindProperty("isDeletable");
        isAllowLevelExceedDatasProperty = serializedObject.FindProperty("isAllowLevelExceedDatas");
        maxLevelProperty = serializedObject.FindProperty("maxLevel");
        itemDatasProperty = serializedObject.FindProperty("itemDatas");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();

        DrawSettings();
        DrawItemDatas();

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawSettings()
    {
        if (!DrawFoldoutTitle("Setting"))
            return;

        EditorGUILayout.PropertyField(maxStackProperty);
        EditorGUILayout.PropertyField(isDeletableProperty);
    }

    private void DrawItemDatas()
    {
        // Item의 Data가 아무것도 존재하지 않으면 1개를 자동적으로 만들어줌
        if (itemDatasProperty.arraySize == 0)
        {
            // 배열 길이를 늘려서 새로운 Element를 생성
            itemDatasProperty.arraySize++;
            // 추가한 Data의 Level을 1로 설정
            itemDatasProperty.GetArrayElementAtIndex(0).FindPropertyRelative("level").intValue = 1;
        }

        if (!DrawFoldoutTitle("Data"))
            return;

        EditorGUILayout.PropertyField(isAllowLevelExceedDatasProperty);

        // Level 상한 제한이 없다면 MaxLevel을 그대로 그려주고,
        // 상한 제한이 있다면 MaxLevel을 상한으로 고정 시키는 작업을 함
        if (isAllowLevelExceedDatasProperty.boolValue)
            EditorGUILayout.PropertyField(maxLevelProperty);
        else
        {
            // Property를 수정하지 못하게 GUI Enable의 false로 바꿈
            GUI.enabled = false;
            var lastIndex = itemDatasProperty.arraySize - 1;
            // 마지막 ItemData(= 가장 높은 Level의 Data)를 가져옴
            var lastItemData = itemDatasProperty.GetArrayElementAtIndex(lastIndex);
            // maxLevel을 마지막 Data의 Level로 고정
            maxLevelProperty.intValue = lastItemData.FindPropertyRelative("level").intValue;
            // maxLevel Property를 그려줌
            EditorGUILayout.PropertyField(maxLevelProperty);
            GUI.enabled = true;
        }

        for (int i = 0; i < itemDatasProperty.arraySize; i++)
        {
            var itemDataProperty = itemDatasProperty.GetArrayElementAtIndex(i);

            EditorGUILayout.BeginVertical("HelpBox");
            {
                // Data의 Level과 Data 삭제를 위한 X Button을 그려주는 Foldout Title을 그려줌
                // 단, 첫번째 Data(= index 0) 지우면 안되기 때문에 X Button을 그려주지 않음
                // X Button을 눌러서 Data가 지워지면 true를 return함
                if (DrawRemovableLevelFoldout(itemDatasProperty, itemDataProperty, i, i != 0))
                {
                    // Data가 삭제되었으며 더 이상 GUI를 그리지 않고 바로 빠져나감
                    // 다음 Frame에 처음부터 다시 그리기 위함
                    EditorGUILayout.EndVertical();
                    break;
                }

                if (itemDataProperty.isExpanded)
                {
                    EditorGUI.indentLevel += 1;

                    var levelProperty = itemDataProperty.FindPropertyRelative("level");
                    // Level Property를 그려주면서 Level 값이 수정되면 Level을 기준으로 EffectDatas를 오름차순으로 정렬해줌
                    DrawAutoSortLevelProperty(itemDatasProperty, levelProperty, i, i != 0);

                    EditorGUILayout.PropertyField(itemDataProperty.FindPropertyRelative("rarity"));

                    EditorGUILayout.PropertyField(itemDataProperty.FindPropertyRelative("gameObjectLoader"));

                    EditorGUILayout.PropertyField(itemDataProperty.FindPropertyRelative("levelUpCosts"));

                    EditorGUILayout.PropertyField(itemDataProperty.FindPropertyRelative("customData"));

                    var isUseableProperty = itemDataProperty.FindPropertyRelative("isUseable");
                    EditorGUILayout.PropertyField(isUseableProperty);

                    var needStackToUseProperty = itemDataProperty.FindPropertyRelative("needStackToUse");
                    var isConsumableProperty = itemDataProperty.FindPropertyRelative("isConsumable");
                    var useConditionsProperty = itemDataProperty.FindPropertyRelative("useConditions");
                    var useActionsProperty = itemDataProperty.FindPropertyRelative("useActions");
                    var useAnimationParameterProperty = itemDataProperty.FindPropertyRelative("useAnimationParameter");

                    if (isUseableProperty.boolValue)
                    {
                        EditorGUILayout.PropertyField(needStackToUseProperty);
                        EditorGUILayout.PropertyField(isConsumableProperty);
                        EditorGUILayout.PropertyField(useAnimationParameterProperty);

                        EditorGUILayout.Space();

                        EditorGUILayout.PropertyField(useConditionsProperty);
                        EditorGUILayout.PropertyField(useActionsProperty);
                    }
                    else
                    {
                        needStackToUseProperty.intValue = 0;
                        isConsumableProperty.boolValue = false;
                        useAnimationParameterProperty.stringValue = string.Empty;
                        useConditionsProperty.arraySize = 0;
                        useActionsProperty.arraySize = 0;
                    }

                    var isEquipableProperty = itemDataProperty.FindPropertyRelative("isEquipable");
                    EditorGUILayout.PropertyField(isEquipableProperty);

                    var equipmentCategoryProperty = itemDataProperty.FindPropertyRelative("equipmentCategory");
                    var equipConditionsProperty = itemDataProperty.FindPropertyRelative("equipConditions");
                    var equipBonusStatsProperty = itemDataProperty.FindPropertyRelative("equipBonusStats");
                    var equipActionsProperty = itemDataProperty.FindPropertyRelative("equipActions");

                    if (isEquipableProperty.boolValue)
                    {
                        EditorGUILayout.PropertyField(equipmentCategoryProperty);

                        EditorGUILayout.Space();

                        EditorGUILayout.PropertyField(equipConditionsProperty);
                        EditorGUILayout.PropertyField(equipBonusStatsProperty);
                        EditorGUILayout.PropertyField(equipActionsProperty);
                    }
                    else
                    {
                        equipmentCategoryProperty.objectReferenceValue = null;
                        equipConditionsProperty.arraySize = 0;
                        equipBonusStatsProperty.arraySize = 0;
                        equipActionsProperty.arraySize = 0;
                    }

                    var isSellableProperty = itemDataProperty.FindPropertyRelative("isSellable");
                    EditorGUILayout.PropertyField(isSellableProperty);

                    var priceProperty = itemDataProperty.FindPropertyRelative("price");

                    if (isSellableProperty.boolValue)
                        EditorGUILayout.PropertyField(priceProperty);
                    else
                    {
                        // managedReferenceValue는 SerializeReference Attribute를 적용한 변수
                        priceProperty.managedReferenceValue = null;
                    }

                    EditorGUILayout.Space();

                    EditorGUI.indentLevel -= 1;
                }
            }
            EditorGUILayout.EndVertical();
        }

        // ItemDatas에 새로운 Data를 추가하는 Button
        if (GUILayout.Button("Add New Level"))
        {
            // 배열 길이를 늘려서 새로운 Element를 생성
            var lastArraySize = itemDatasProperty.arraySize++;
            // 새 Element Property를 가져옴
            var newElementProperty = itemDatasProperty.GetArrayElementAtIndex(lastArraySize);
            // 이전 Element Property를 가져옴
            var prevElementProperty = itemDatasProperty.GetArrayElementAtIndex(lastArraySize - 1);
            // 새 Element의 Level은 이전 Element Level + 1
            var newElementLevel = prevElementProperty.FindPropertyRelative("level").intValue + 1;
            newElementProperty.FindPropertyRelative("level").intValue = newElementLevel;

            // 새 Element의 Soft Copy된 Module들을 Deep Copy함     
            CustomEditorUtility.DeepCopySerializeReference(newElementProperty.FindPropertyRelative("customData"));
            CustomEditorUtility.DeepCopySerializeReferenceArray(newElementProperty.FindPropertyRelative("useConditions"));
            CustomEditorUtility.DeepCopySerializeReferenceArray(newElementProperty.FindPropertyRelative("useActions"));
            CustomEditorUtility.DeepCopySerializeReferenceArray(newElementProperty.FindPropertyRelative("equipConditions"));
            CustomEditorUtility.DeepCopySerializeReferenceArray(newElementProperty.FindPropertyRelative("equipActions"));
            CustomEditorUtility.DeepCopySerializeReference(newElementProperty.FindPropertyRelative("price"));
        }
    }
}