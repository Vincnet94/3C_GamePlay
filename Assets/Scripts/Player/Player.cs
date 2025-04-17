using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity<Player>
{
    public PlayerEvents playerEvents;
    public PlayerInputManager inputs { get; protected set; }
    public PlayerStatsManager stats { get; protected set; } // 这就是实体的属性，只不过我们特化了Player，以后怪物是不是也会有这个属性呢？
    
  
    public int jumpCounter { get; protected set; }  // 这是跳跃计数器
    public bool holding { get; protected set; } // 这个属性判断人物是不是在墙上挂着
    
    protected virtual void InitializedInputs()
    {
        inputs = GetComponent<PlayerInputManager>();
    }

    protected virtual void InitializedStats()
    {
        stats = GetComponent<PlayerStatsManager>();
    }
    
    protected override void Awake()
    {
        base.Awake();
        InitializedInputs();
        InitializedStats();
    }
    
    public virtual void Accelerate(Vector3 direction)
    {
        // 人物在转身时需要阻力，这样看起来更加平滑真实，那么什么时候能转身呢？肯定是在地面的时候
        // 在地面上转身又分为走路和跑步，那跑的时候转身肯定和走的时候不一样，我们就需要用到上文设置好的系数了。
        var turningDrag = isGrounded && inputs.GetRun() ? stats.current.runningTurnnignDrag : stats.current.turningDrag;
        
        // 加速度，在地面上时人物的加速度应当是多少？这取决于人物是否在跑，当然这里的数值都在PlayerStats中预设好了，之后还可以通过Inspector窗口去修改。
        var acceleration = isGrounded && inputs.GetRun() ? stats.current.runningAcceleration : stats.current.acceleration;
        // 最终加速度，那如果人物不在地面上，在空中时要采用空中的加速度，这时和之前计算出的加速度进行一次判断，到底是在空中，还是在地面。
        var finalAcceleration = isGrounded ? acceleration : stats.current.airAcceleration;
        
        // 最高的速度，速度当然是要变化的，不管是跑步还是走路都要加速，随后才能到达最高的速度，它要有一个过程。当然，人物移动的速度是有极限的。
        var topSpeed = inputs.GetRun() ? stats.current.runningTopSpeed : stats.current.topSpeed;
        
        // 我们只算出来这些数据是不够的，那既然要模拟这个由慢到快的过程，就需要更详细的去写，所以再来一个函数。
        Accelerate(direction, turningDrag, finalAcceleration, topSpeed);
    }
    
    public virtual void FaceDirectionSmooth(Vector3 direction)
    { 
        // 要注意这个direction实际上是lateralVelocity
        FaceDirection(direction, stats.current.rotationSpeed);
    }
    
    public virtual void Decelerate()
    {
        // 我们既然要刹车了，刹车总得有个力的大小吧。
        // 所以我们需要定义这个deceleration，这是刹车的反向速度，到时候和侧向速度进行抵消。
        Decelerate(stats.current.deceleration);
    }
    
    public virtual void Friction()
    {
        // 这个摩擦力我们没有声明，那就去PlayerStats里面加上
        Decelerate(stats.current.friction);
    }
}
