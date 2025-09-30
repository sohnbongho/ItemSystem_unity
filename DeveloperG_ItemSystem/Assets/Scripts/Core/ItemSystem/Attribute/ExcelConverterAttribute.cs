using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class ExcelConverterAttribute : Attribute
{
    private readonly Type converterType;

    public Type ConverterType => converterType;

    public ExcelConverterAttribute(string converterTypeName)
    {
        if (converterTypeName == null)
            Debug.LogError("converterTypeName is null");

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            converterType = assembly.GetType(converterTypeName);
            if (converterType != null)
                break;
        }

        if (converterType == null)
            Debug.LogError($"converterType is null, {converterTypeName} was not found.");
    }
}
