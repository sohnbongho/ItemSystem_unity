using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class SerializedPropertyExtension
{
    public static Type GetTargetType(this SerializedProperty property)
    {
        var parentType = property.serializedObject.targetObject.GetType();
        string replacePropertyPath = Regex.Replace(property.propertyPath, @"Array\.data\[\d+\]\.", "");
        string[] fieldNames = replacePropertyPath.Split(".");
        var bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        foreach (var fieldName in fieldNames)
        {
            parentType = parentType.GetField(fieldName, bindingFlags).FieldType;
            if (parentType.IsArray)
                parentType = parentType.GetElementType();
        }

        return parentType;
    }
}