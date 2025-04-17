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
   
    public Vector3 verticalVelocity // 这里定义了垂直速度，我们只用获取或者修改y的值就行了。
    {
        get { return new Vector3(0, velocity.y, 0);}
        set { velocity = new Vector3(velocity.x, value.y, velocity.z); }
    }
    
    public bool isGrounded { get; protected set; } = true; // 默认在地面上
    
    // 这玩意是干嘛的，假如我们之后做了一些buff，给人物上了给加速buff，那他转身跑路的速度都得加快，在这里留个口子，到时候改这些系数就行了
    public float turningDragMultiplier { get; set; } = 1f;
    public float topSpeedMultiplier { get; set; } = 1f;
    public float accelerationMultiplier { get; set; } = 1f;
    public float decelerationMultiplier { get; set; } = 1f;
    
    public CharacterController controller { get; protected set; }

    protected virtual void HandleState()
    {
        // 当在状态中时，执行状态内的东西
        states.Step();
    }
    
    protected virtual void HandleController()
    {
        if (controller.enabled)
        {
            // 让角色控制器去控制它移动，之前写的就不需要了。
            controller.Move(velocity * Time.deltaTime);
            return;
        }
        // 没有角色控制器的时候我们还是要用这个
        transform.position += velocity * Time.deltaTime;
    }

    protected virtual void InitializeStateManager()
    {
        states = GetComponent<EntityStateManager<T>>();
    }
    
    protected virtual void InitializeController()
    {
        // 从挂载该脚本的对象身上拿角色控制器，如果没有那就给他添加一个。
        controller = GetComponent<CharacterController>();
        if (!controller)
        {
            controller = gameObject.AddComponent<CharacterController>();
        }
        // 对它的基础属性进行一些设置
        controller.skinWidth = 0.005f;
        controller.minMoveDistance = 0;
    }
    
    
    protected virtual void Awake()
    {
        InitializeStateManager();
        InitializeController();
    }
    
    protected virtual void Update()
    {
        // 每帧调用执行状态
        HandleState();
        HandleController();
    }
    
    
    public virtual void Accelerate(Vector3 direction, float turningDrag, float acceleration, float topSpeed)
    {
        // 同样的，由于算这些数据很费劲啊，如果输入的移动方向无效的话就不要算了

        // 要注意的是，一层一层往上看，我们传进来的这个direction是个单位向量，而且它的y值是0，也就是说它实际上是我们要达到的目标朝向。
        // 但是我们就一定要转到direction所指的方向去吗？
        // 不是的，我们只是目标是这个方向，然后给人物这个方向的加速度，让人物自己去转动，一旦我们的输入停止，加速度就不加了，这样它就可以平滑的转向移动了。

        if (direction.sqrMagnitude > 0)
        {
            // 这个speed是direction与侧向速度的点积，很容易发现两个向量的y值都是0，所以得到的speed实际上是xz面上这两个向量夹角的余弦值。
            // 这个余弦值 如果 等于-1，说明这两个向量方向相反，如果等于1，则说明它们方向相同，如果等于0，则说明是垂直的。
            // 这个lateralVelocity是侧向速度，它的方向代表惯性的方向，它的模长代表在这个方向上的速度。
            var speed = Vector3.Dot(direction, lateralVelocity);
            
            // 我这里没跟课程一样，我把这个变量命名为newVelocity，不要跟我们在类里声明的velocity重名，目的是方便理解这个velocity到底是什么东西。光说这个速率太朦胧太模糊了。
            // 我们这个新变量很容易看出来就是：传入的方向向量 * 算出的余弦值 实际上就是往这个方向加了长度。
            // 那你很容易看出来，direction是单位向量，乘以speed，也就是说newVelocity就是在输入方向上的速度，它的模长代表它在这个方向上的速度值。
            // 假设我们要转个小弯，那这个newVelocity实际上就是我们在新的方向上获得的速度向量。
            var newVelocity = direction * speed;
            // 这就很简单了，就是算了一个新向量出来，因为你毕竟要转向到新的方向上去，你得有个反方向调整，所以是 lateralVelocity - newVelocity
            // 比如，角色原本朝着左边移动，现在要转向右边，turningVelocity 就体现了从向左的速度转变到向右的速度过程中所需要的额外速度
            var turningVelocity = lateralVelocity - newVelocity;
            // 这是转向的阻力衰减，这和后面的Vector3.MoveTowards有关系，目的是平滑衰减
            var turningDelta = turningDrag * turningDragMultiplier * Time.deltaTime;
            // 目标最高速度，最高速度乘倍乘系数
            var targetTopSpeed = topSpeed * topSpeedMultiplier;

            
            // lateralVelocity.magnitude相当于lateralVelocity向量的模长，越长代表侧向速度越快
            // 让它和最高速度进行比较，如果没有到最高速度（那么可以对它进行加速）或者 它在倒退时（speed < 0 说明新的方向在原来方向的反方向）
            if (lateralVelocity.magnitude < targetTopSpeed || speed < 0)
            {
                // 让speed进行变化，每次变化的数值就是我们计算好的加速度乘以倍乘系数再乘以每一帧的时间间隔。
                // 说简单点就是 速度 = 加速度 * 时间 这里的时间是每一帧的时间。
                speed += acceleration * accelerationMultiplier * Time.deltaTime;
                // 这里目的是将speed钳制在这个给定的范围内，不能超出最高速度，有正负号的原因是速度是有方向的。
                speed = Mathf.Clamp(speed, -targetTopSpeed, targetTopSpeed);
            }
            
            // 由于speed发生了变化，我们需要更改新的方向上的速度
            newVelocity = direction * speed;
            // 平滑处理
            turningVelocity = Vector3.MoveTowards(turningVelocity, Vector3.zero, turningDelta);
            
            // 计算完成后，我们已经进行了一帧的转向相关的动作，那么此时就要修改一下我们的侧向速度。
            lateralVelocity = newVelocity + turningVelocity;
        }
    }
    
    public virtual void FaceDirection(Vector3 direction, float degreesPerSpeed)
    {
        // 如果侧向速度不为0
        if (direction != Vector3.zero)
        {
            // 获取当前的朝向，注意这里是四元数
            var rotation = transform.rotation;
            // 我们要让他平滑的转动，那就要算出每帧的转动角度，这里用转动速度 * 每帧时间
            var rotationDelta = degreesPerSpeed * Time.deltaTime;
            // 目标方向就是我们侧向速度的方向，因为平滑转动要随着侧向速度的改变而改变，所以让他绕y轴正方向进行旋转。
            var target = Quaternion.LookRotation(direction, Vector3.up);
            
            // 这里真正的让他转起来，让当前朝向朝着目标朝向每帧转动rotationDelta的角度进行旋转。
            transform.rotation = Quaternion.RotateTowards(rotation, target, rotationDelta);
        }
    }
    
    public virtual void Decelerate(float deceleration)
    {
        // 这是每帧要减掉的速度
        var delta = deceleration * decelerationMultiplier * Time.deltaTime;
        
        // 让侧向速度的模长减少delta，相信你看了前面的文档对这些向量的解释，到这里已经不需要再赘述了。
        lateralVelocity = Vector3.MoveTowards(lateralVelocity, Vector3.zero, delta);
    }
}