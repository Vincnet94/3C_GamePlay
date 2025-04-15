using System;
using UnityEngine;

public class ClassTypeName : PropertyAttribute
{
    public Type Type { get; set; }

    public ClassTypeName(Type type)
    {
        this.Type = type;
    }
}