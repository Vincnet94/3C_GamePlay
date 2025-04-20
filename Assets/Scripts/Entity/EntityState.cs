using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 实体会有状态，比如人物在原地喘气，人物往前跑等等
public abstract class EntityState<T> where T : Entity<T>
{
    //实体总是有状态的，那就会有进入状态，退出状态，和在某个状态中
    public UnityEvent onEnter;
    public UnityEvent onExit;

    public float timeSinceEntered { get; protected set; } // 设置一个进入某状态后的时间，比如人物潜水时憋气就需要计时。

    public void Enter(T entity)
    {
        timeSinceEntered = 0f;
        onEnter?.Invoke(); // 当进入状态时，如果有委托事件那就调用
        OnEnter(entity); // 进入状态
    }

    public void Exit(T entity)
    {
        onExit?.Invoke();
        OnExit(entity);
    }

    public void Step(T entity) // 在状态中
    {
        OnStep(entity);
        timeSinceEntered += Time.deltaTime; // 状态中就需要每帧加时间了
    }
    
    public void Contact(T entity, Collider other) // 在状态中
    {
        OnContact(entity, other);
    }
    
    protected abstract void OnEnter(T entity);
    protected abstract void OnExit(T entity);
    protected abstract void OnStep(T entity);
    protected abstract void OnContact(T entity, Collider other);

    
    // 通过字符串获取一个状态。这里使用了Activator类，它使用了反射。
    public static EntityState<T> CreateFromString(string typeName)
    {
        // 返回通过string拿到的状态
        // 这是在干啥呢，就是说我们的这个物体有很多状态，跑啊跳啊的，我传进来一个状态名字，就要去找它对应的那个对象（类），存在那就是找到了，不存在就报错
        Type type = Type.GetType(typeName);
        
        return Activator.CreateInstance(type) as EntityState<T>;
    }

    public static List<EntityState<T>> CreateListFromStringArray(string[] array)
    {
        // 往数组里面添加状态。
        // 我给你了一个状态名称列表，你得给我创建出来一个真正的状态列表出来，里面的内容都是状态对象
        var list = new List<EntityState<T>>();
        foreach (var typeName in array)
        {
            list.Add(CreateFromString(typeName));
        }
        
        return list;
    }
}