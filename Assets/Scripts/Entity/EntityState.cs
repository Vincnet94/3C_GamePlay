using UnityEngine;
using UnityEngine.Events;

// 实体会有状态，比如人物在原地喘气，人物往前跑等等
public abstract class EntityState<T> where T : Entity<T> // 这里会有报错，不用管，回头再来处理。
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

    protected abstract void OnEnter(T entity);
    protected abstract void OnExit(T entity);
    protected abstract void OnStep(T entity);
}