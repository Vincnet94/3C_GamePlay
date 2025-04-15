using UnityEngine;

// 这是实体类，玩家也是实体，怪物也是实体，箱子也是实体，所以要抽象
public abstract class Entity : MonoBehaviour
{
}

// 搞泛型就是为了方便之后的 Player 类和一个 Monster 类，它们都继承自 Entity<Player> 和 Entity<Monster>
public abstract class Entity<T> : Entity where T : Entity<T>
{
    public EntityStateManager<T> states { get; protected set; } // 我们需要当前的状态，才能执行它，所以在物体中要保存它都有什么状态。

    public Vector3 velocity { get; set; }
    
    public Vector3 lateralVelocity // 是velocity的平面版。主要用来模拟惯性，因为你往前走路的时候，突然拐弯肯定会有原来前进方向的惯性。
    {
        get { return new Vector3(velocity.x, 0, velocity.z); }
        set { velocity = new Vector3(value.x, velocity.y, value.z); }   // 不改y值是因为我们之后做跳跃和掉落的时候要单独的改，你走路只会在平面上走，当然不涉及y值的改变了
    }

    protected virtual void HandleState()
    {
        // 当在状态中时，执行状态内的东西
        states.Step();
    }

    protected virtual void InitializeStateManager()
    {
        states = GetComponent<EntityStateManager<T>>();
    }
    
    
    protected virtual void Awake()
    {
        InitializeStateManager();
    }
    
    protected virtual void Update()
    {
        // 每帧调用执行状态
        HandleState();
    }
}