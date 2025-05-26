using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityStateManager : MonoBehaviour
{
    public EntityStateManagerEvents events;
}

public abstract class EntityStateManager<T> : EntityStateManager where T : Entity<T>
{
    protected abstract List<EntityState<T>> GetStateList();
    
    protected List<EntityState<T>> m_list = new List<EntityState<T>>(); // 状态列表
    protected Dictionary<Type, EntityState<T>> m_states = new Dictionary<Type, EntityState<T>>();   // 如果我们想拿到状态列表里面的某个状态，就需要遍历状态列表，那样性能损耗太大了，所以使用一个字典来保存
   
    public T entity { get; protected set; } // 哪个实体，Player or Enemy
    public EntityState<T> current { get; protected set; }   // 当前是什么状态
    public EntityState<T> last { get; protected set; } // 我们要记录上一个状态是什么，我们有时候需要做一些功能时会用到。假如实体现在在空中，你要知道它是因为什么在空中，被人打倒空中了还是自己跳起来在空中了，才好执行下一步去切换不同的状态。
    public int lastIndex => m_list.IndexOf(last);
    public int index => m_list.IndexOf(current);       // 当前状态索引
    
    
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
    
    public virtual void Change(int to)
    {
        if (to >= 0 && to < m_list.Count)
        {
            Change(m_list[to]);
        }
    }
    
     // 我们要切换到什么状态，就用这个泛型函数去切换，在它里面加一层保护，避免传null进去报错
    public virtual void Change<TState>() where TState : EntityState<T>
    {
        var type = typeof(TState);
        if (m_states.ContainsKey(type))
        {
            // 判断状态列表里面有没有这个状态，有就切换，没有就不切换
            Change(m_states[type]);
        }
    }
    
    // 真正的切换操作
    public virtual void Change(EntityState<T> toState)
    {
        // 如果这个状态不是空的（这是避免别的地方直接调用的时候出错）且游戏没有暂停
        if (toState != null && Time.timeScale > 0)
        {
            // 如果当前状态不是空的
            if (current != null)
            {
                // 我们需要让当前状态退出
                current.Exit(entity);
                
                // 加上当前状态退出了要发送的事件
                events.onExit.Invoke(current.GetType());
                
                // 退出的同时记录下当前的状态
                last = current;
            }
            // 改变状态并进入
            current = toState;
            current.Enter(entity);
            
            // 加上进入当前状态发送的事件
            events.onEnter.Invoke(current.GetType());
            // 加上状态改变发送的事件
            events.onChange?.Invoke();
        }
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
    
    public virtual void Contact(Collider other)
    {
        // 当前状态不是空 且 没有暂停时
        if (current != null && Time.timeScale > 0)
        {
            // 触发当前状态的OnContact函数，这需要在EntityState中声明
            current.Contact(entity, other);
        }
    }
    
    // 这是用来判断当前状态和传入状态是否一致的
    public virtual bool IsCurrentOfType(Type type)
    {
        if (current == null)
        {
            return false;
        }

        return current.GetType() == type;
    }
    
    // 检查状态中有没有扒在边缘的状态用到的
    public virtual bool ContainsStateOfType(Type type)
    {
        return m_states.ContainsKey(type);
    }
    
    protected virtual void Start() // 这里一定要改成protected or public
    {
        // 在开始时初始化实体
        InitializedEntity();    // 真正能够执行，是因为挂载了子类PlayerStateManager，它继承所有非私有成员、方法，一运行， 由于 子类没有重写 Start 方法，所以实际上调用的是从 父类继承过来的 Start 方法
        // 在开始时初始化状态列表
        InitializedStates();
    }
}