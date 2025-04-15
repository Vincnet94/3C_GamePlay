using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityStateManager : MonoBehaviour
{
}

public abstract class EntityStateManager<T> : EntityStateManager where T : Entity<T>
{
    protected abstract List<EntityState<T>> GetStateList();
    
    protected List<EntityState<T>> m_list = new List<EntityState<T>>(); // 状态列表
    protected Dictionary<Type, EntityState<T>> m_states = new Dictionary<Type, EntityState<T>>();   // 如果我们想拿到状态列表里面的某个状态，就需要遍历状态列表，那样性能损耗太大了，所以使用一个字典来保存
    public EntityState<T> current { get; protected set; }   // 当前有什么状态
    public T entity { get; protected set; } // 谁，Player or Enemy
    
    
    // 初始化这个列表和字典
    protected virtual void InitializedStates()
    {
        // 这是已经声明的抽象方法，直接使用
        m_list = GetStateList();
        // 遍历列表，将状态存入字典，如果有相同状态就不存了。
        foreach (var state in m_list)
        {
            var type = state.GetType();
            if (!m_states.ContainsKey(type))
            {
                m_states.Add(type, state);
            }
        }

        // 当前状态是状态列表中的第一个
        if (m_list.Count > 0)
        {
            current = m_list[0];
        }
    }
    
    // 上面的这个实体我们没有对其进行初始化，那么我们加上初始化的函数
    protected virtual void InitializedEntity()
    {
        // 很容易理解，谁挂了对应的脚本，谁就是什么类型的实体。在课程中第10节才补上了这句话，我想提前补上应该能减少一些疑惑
        this.entity = GetComponent<T>();
    }
    
    protected virtual void Start()
    {
        // 在开始时初始化实体
        InitializedEntity();
        
        // 在开始时初始化状态列表
        InitializedStates();
    }

    
    // 在状态管理器中，对状态进行调用。
    public virtual void Step()
    {
        if (current != null && Time.timeScale > 0) // 当前有状态且游戏没暂停
        {
            // 让这个实体的当前状态生效
            current.Step(entity);
            // 到这你可能蒙了，但是进入current.Step()看看，它是我们早就实现了的
            // 它被每帧调用，同时在它内部调用了OnStep()函数，而OnStep则是我们在具体的某一个状态中实现的，比如我们已经做出的IdlePlayerState。
        }
    }
}