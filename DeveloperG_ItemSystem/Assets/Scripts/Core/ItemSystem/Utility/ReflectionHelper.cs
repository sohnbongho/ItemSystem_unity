using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System;
using UnityEngine;

public static class ReflectionHelper
{
    private static FieldInfo FindFieldInfo(object obj, string key)
    {
        Type objType = obj.GetType();
        FieldInfo fieldInfo = null;

        while (objType != null)
        {
            fieldInfo = objType.GetField(key, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (fieldInfo != null)
                break;
            
            objType = objType.BaseType;
        }

        return fieldInfo;
    }

    public static void SetValue(object obj, string key, object value)
    {
        var fieldInfo = FindFieldInfo(obj, key);
        fieldInfo.SetValue(obj, value);
    }

    public static T GetValue<T>(object obj, string key)
    {
        var fieldInfo = FindFieldInfo(obj, key);
        return (T)fieldInfo.GetValue(obj);
    }
}
