using UnityEngine;

// 这是实体类，玩家也是实体，怪物也是实体，箱子也是实体，所以要抽象
public abstract class Entity : MonoBehaviour
{
}

// 搞泛型就是为了方便之后的 Player 类和一个 Monster 类，它们都继承自 Entity<Player> 和 Entity<Monster>
public abstract class Entity<T> : Entity where T : Entity<T>
{
    public EntityStateManager<T> states { get; protected set; } // 我们需要当前的状态，才能执行它，所以在物体中要保存它都有什么状态。

    // 用Vector3表示速度便于精确描述物体在三维空间中各个方向的速度分量，如：
    // x 轴分量可表示物体在左右方向上的速度。
    // y 轴分量可表示物体在上下方向上的速度，像物体的跳跃、下落等运动就依靠这个分量来模拟。
    // z 轴分量可表示物体在前后方向上的速度。
    public Vector3 velocity { get; set; }   
    
    public Vector3 lateralVelocity // 是velocity在水平面上的投影。主要用来模拟惯性，因为你往前走路的时候，突然拐弯肯定会有原来前进方向的惯性。
    {
        get { return new Vector3(velocity.x, 0, velocity.z); }
        set { velocity = new Vector3(value.x, velocity.y, value.z); }   // 不改y值是因为我们之后做跳跃和掉落的时候要单独的改，你走路只会在平面上走，当然不涉及y值的改变了
    }
    
    public bool isGrounded { get; protected set; } = true; // 默认在地面上
    
    // 这玩意是干嘛的，假如我们之后做了一些buff，给人物上了给加速buff，那他转身跑路的速度都得加快，在这里留个口子，到时候改这些系数就行了
    public float turningDragMultiplier { get; set; } = 1f;
    public float topSpeedMultiplier { get; set; } = 1f;
    public float accelerationMultiplier { get; set; } = 1f;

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