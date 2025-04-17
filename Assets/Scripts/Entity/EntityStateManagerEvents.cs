using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class EntityStateManagerEvents
{
    // 切换动画时的事件
    public UnityEvent onChange;
    // 进入动画时的事件
    public UnityEvent<Type> onEnter;
    // 退出动画时的事件
    public UnityEvent<Type> onExit;
}
