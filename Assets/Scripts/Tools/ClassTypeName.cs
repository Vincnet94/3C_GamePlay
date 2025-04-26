using System;
using UnityEngine;

// 自定义特性，核心价值是 通过声明式编程为代码添加额外的描述信息（打标签）
public class ClassTypeName : PropertyAttribute
{
    public Type Type { get; set; }

    public ClassTypeName(Type type)
    {
        this.Type = type;
    }
}