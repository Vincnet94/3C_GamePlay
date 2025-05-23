using UnityEngine;
using UnityEngine.Splines;

// 这是实体类，玩家也是实体，怪物也是实体，箱子也是实体，所以要抽象
public abstract class Entity : MonoBehaviour
{
    public EntityEvents entityEvents;
    
    protected Collider[] m_contactBuffer = new Collider[10];    // 缓存区，存储与当前Entity发生接触的碰撞体信息
    protected CapsuleCollider m_collider;
    protected Rigidbody m_rigidbody;    // 刚体，这是为了在导轨上使用自定义碰撞保留的
    
    protected readonly float m_groundOffset = 0.1f; // 为了提高地面检测的稳定性和准确性，避免因浮点数误差和复杂地面情况导致的误判。通过增加一定的检测距离，能够确保角色在各种情况下都能正确地检测到地面。
    
    public CharacterController controller { get; protected set; }
    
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
    
    // 这玩意是干嘛的，假如我们之后做了一些buff，给人物上了给加速buff，那他转身跑路的速度都得加快，在这里留个口子，到时候改这些系数就行了
    // C# 6.0支持法自动属性支持直接初始化，相当于
    // private float _turningDragMultiplier = 1f;
    // public float turningDragMultiplier
    // {
    //     get { return _turningDragMultiplier; }
    //     set { _turningDragMultiplier = value; }
    // }
    public float turningDragMultiplier { get; set; } = 1f;
    public float topSpeedMultiplier { get; set; } = 1f;
    public float accelerationMultiplier { get; set; } = 1f;
    public float decelerationMultiplier { get; set; } = 1f;
    public float gravityMultiplier { get; set; } = 1f;
    
    
    public RaycastHit groundHit;    // 记录一下射线发射到脚下碰撞到的物体
    public bool isGrounded { get; protected set; } = true; // 默认在地面上
    public float lastGroundTime { get; protected set; } // 上一次在地面上是什么时候
    public float originHeight { get; protected set; }    // 实体的原始高度，因为有些时候实体进行一些动作比如蹲下的时候，高度会变化，这里记录它的原始高度
    public float groundAngle { get; protected set; }
    public Vector3 groundNormal { get; protected set; }
    public Vector3 localSlopeDirection { get; protected set; }
    
  
    public float height => controller.height;   // 相当于只有get属性 角色的controller的高度，默认为2，就是CharacterController创建出来的那个胶囊体的高度。
    public float radius => controller.radius;   // 胶囊体两端半球的半径
    public Vector3 center => controller.center; // 胶囊体的中心点坐标，注意这里是相对坐标，一般情况下是(0,0,0)
    public Vector3 position => transform.position + center; // 获取人物坐标再加上胶囊体中心的坐标
    
    // controller.stepOffset：台阶偏移量，以米为单位，高度低于该值的台阶不会阻挡前进
    // setPosition 是 角色当前位置坐标 减去 y 坐标中的 height * 0.5f - controller.stepOffset 的值。它是一个点
    // transform.up 与斜坡无关，如果角色没有发生 x or z旋转，那么始终向上，与Y轴正方向一致
    // 只要小于setPosition，角色就能走过去，否则需要跳跃，如，初始：（0，3，0） - （0，1，0） * （2*0.5 - 0.3） = （0，2.3，0），而地板高为2，所以实际为（0，0.3，0）
    public Vector3 stepPosition => position - transform.up * (height * 0.5f - controller.stepOffset);
    
    // 获取实体忽略任何碰撞体大小调整后的位置
    // 一般 position，y 与 transform.up * height * 0.5f 相抵消，
    // 如：初始position（0，1，0）、hight = 2，蹲下后position（0,0.5,0）、hight = 1
    public Vector3 unsizedPosition => position - transform.up * height * 0.5f + transform.up * originHeight * 0.5f; 
    
    
    public float positionDelta { get; protected set; }  // 位置的移动量
    public Vector3 lastPosition { get; set; }   // 上一帧的位置
    
    
    public SplineContainer rails { get; protected set; }    // 在哪条导轨上
    public bool onRails { get; set; }    // 是否在导轨上
    
    // 这些是工具函数
    
    // 这里是我们做射线检测的函数，传入的参数是：
    // 检测的方向，检测的距离，返回碰到的物体信息，检测所在的物理层级（默认是Default），检测该射线是否命中触发器（默认忽略）
    public virtual bool SphereCast(Vector3 direction, float distance, out RaycastHit hit,
        int layer = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
    {
        // 算出我们要发射的射线长度，这里为啥要减去半径呢，是因为球形射线检测的时候发射的是一个带一个半球的圆柱体，实际上检测的就是人物脚下offset距离碰到地面没有。
        // 射线长度，等于0.6
        var castDistance = Mathf.Abs(distance - radius);
        
        // 调用真正的球体射线检测函数，地板（0，2，0），position = (0,3,0), radius = 0.5, direction为向下，castDistance = 0.6
        return Physics.SphereCast(position, radius, direction, out hit, castDistance, layer, queryTriggerInteraction);
        // 到此我们就得到了脚下有没有东西的结果了。
    }
    
    // 看函数名就知道了，我们有时候发射的射线碰到的坐标有可能在台阶下面，但是人物实际上在台阶上面
    public virtual bool IsPointUnderStep(Vector3 point)
    {
        // 返回值：台阶偏移点如果在射线碰撞坐标的上方，就是true，（我们希望是true，这样角色能正常落地）
        return stepPosition.y > point.y;
    }
    
    // 这个函数目的是为了获取到与角色的胶囊体 碰撞到 的所有collider
    public virtual int OverlapEntity(Collider[] result, float skinOffset = 0)
    {
        var contactOffset = skinOffset + controller.skinWidth + Physics.defaultContactOffset;   // 0 + 0.005 + 0.01 = 0.015
        var overlapsRadius = radius + contactOffset;    // 0.5 + 0.015 = 0.515
        var offset = (height + contactOffset) * 0.5f - overlapsRadius;  // 1.0075 - 0.515 = 0.4925，得出point0与中心值的距离
        var top = position + Vector3.up * offset;
        var bottom = position + Vector3.down * offset;
        
        // 以上都是在计算检测胶囊体的大小的参数，之所以这么算这些参数，是为了最后让胶囊体比 characterController 范围大一点，这样检测能更准一点
        // 由于 characterController 在胶囊体范围内，所以会检测到自己
        return Physics.OverlapCapsuleNonAlloc(top, bottom, overlapsRadius, result);
    }
    
    public virtual void ApplyDamage(int damage, Vector3 origin)
    {
    }
    
    // 调用处是这样的：CapsuleCast(transform.forward, stats.current.pickDistance, out var hit)
    public virtual bool CapsuleCast(Vector3 direction, float distance, int layer = Physics.DefaultRaycastLayers, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
    {
        return CapsuleCast(direction, distance, out _, layer, queryTriggerInteraction);
    }
    // 调用的是这种，上面那种只不过是没有返回hit的同样方法
    public virtual bool CapsuleCast(Vector3 direction, float distance, out RaycastHit hit, int layer = Physics.DefaultRaycastLayers, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
    {
        // 这里origin应该是多加了一次center，幸好center是(0，0，0)，不然就算错了
        // origin是 position 沿 direction 方向移动 radius 距离的点
        var origin = position - direction * radius /*+ center*/;
        // 这里offset就是角色胶囊体一半的高度（去掉半球高度的），这是个向量，方向向上
        var offset = transform.up * (height * 0.5f - radius);
        // top点就是origin向上挪动胶囊体中 offset的距离，这个点在角色胶囊体圆柱部分的最上面的圆上
        var top = origin + offset;
        // bottom 当然就在角色胶囊体圆柱的底部了
        var bottom = origin - offset;
        
        // 由 top 向 bottom 及 radius 确定了一个胶囊体A，向direction方向发射 distance + radius的距离，检测在这个距离内与这个胶囊体A碰撞的所有物体
        return Physics.CapsuleCast(top, bottom, radius, direction, out hit, distance + radius, layer, queryTriggerInteraction);
    }
    
     
    // 看看点是否合适
    public virtual bool FitsInPosition(Vector3 position)
    {
        // 半径是 角色控制器半径 - 角色控制器的碰撞皮肤宽度
        var radius = controller.radius - controller.skinWidth;
        // 偏移量 是 身高的一半 - 半径 （即胶囊体圆柱部分高度的一半）
        var offset = height * 0.5f - radius;
        // 检测胶囊体的圆柱上部中心点 是 当前角色位置加上向上偏移量
        var top = position + Vector3.up * offset;
        // 检测胶囊体的圆柱下部中心点 是 当前角色位置加上向下偏移量
        var bottom = position - Vector3.up * offset;
        
        // 检查有没有物体和这个设定的胶囊体重合，没有重合的时候才能爬上去，不然你爬上去就被挡住了
        return !Physics.CheckCapsule(top, bottom, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}


// 搞泛型就是为了方便之后的 Player 类和一个 Monster 类，它们都继承自 Entity<Player> 和 Entity<Monster>
public abstract class Entity<T> : Entity where T : Entity<T>
{
    public EntityStateManager<T> states { get; protected set; } // 我们需要当前的状态，才能执行它，所以在物体中要保存它都有什么状态。
    
    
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
        controller.skinWidth = 0.005f;      // 建议设置为半径的10%。通俗来说就是角色可以和刚体穿模多少，默认半径0.05
        controller.minMoveDistance = 0;     // 大多数情况下为0，可以用来减少抖动
        originHeight = controller.height;
    }
    
    
    protected virtual void Awake()
    {
        InitializeStateManager();
        InitializeController();
    }

    protected virtual void Update()
    {
        // 当角色控制器启用时才去检测这些东西
        if (controller.enabled || m_collider != null)
        {
            HandleState();
            HandleController();
            HandleSpline();
            HandleGround();
            HandleContacts();
            OnUpdate();
        }
    }

    protected virtual void LateUpdate()
    {
        if (controller.enabled)
        {
            HandlePosition();
        }
    }
    
    protected virtual void OnUpdate()
    {
    }
    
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
    
    protected virtual void HandleSpline()
    {
        // 这个是因为 不是所有的实体都是上半身和下半身一样高的
        var distance = (height * 0.5f) + height * 0.5f;
        // 检测一下，向下的distance距离里面有没有导轨
        if (SphereCast(-transform.up, distance, out var hit) && hit.collider.CompareTag(GameTags.InteractiveRail))
        {
            // 如果没在导轨上且在下落
            if (!onRails && verticalVelocity.y <= 0)
            {
                // 进入导轨
                EnterRail(hit.collider.GetComponent<SplineContainer>());
            }
        }
        else // 否则退出导轨
        {
            ExitRail();
        }
    }
    
    // 检测是否在地面上
    protected virtual void HandleGround()
    {
        // 首先我们要计算角色离地面的高度，这个高度就是角色的controller的高度 * 0.5 再加上地面的偏移量。这个偏移量是个常量。所以我们在上面声明这两个参数
        // 等于1.1
        var distance = (height * 0.5f) + m_groundOffset;   
        // 我们需要检测现在角色脚下的情况，但是我们还需要拿到射线都碰到了什么以便以后使用，所以需要再封装一层函数。
        // 这里的判断是如果脚下有东西 且 垂直速度小于等于0，即有可能待机，有可能正在下落，如：
        // 1. 实体下落时即将接触地面，返回true
        // 2. 实体在地面上静止，返回true 
        if (SphereCast(Vector3.down, distance, out var hit) && verticalVelocity.y <= 0)
        {
            // 如果角色不在地面上
            if (!isGrounded)
            {
                // 第一种情况：当角色即将落地时，这里要检测是否可以正常落地
                if (EvaluateLanding(hit))
                {
                    // 正常落地，就进入落地函数
                    EnterGround(hit);
                }
                else
                {
                    // 不能正常落地（例如遇到高边缘），则调用 HandleHighLedge 方法处理高边缘情况，避免角色卡在边缘上
                    HandleHighLedge(hit);
                }
            }
            // 否则，isGrounded = true时，就要检测这个射线检测到的东西，是否在这个台阶偏移量范围内，是的话就要更新地面了
            else if (IsPointUnderStep(hit.point)) 
            {
                UpdateGround(hit);

                if (Vector3.Angle(hit.normal, Vector3.up) >= controller.slopeLimit)
                {
                    HandleSlopeLimit(hit);
                }
            }
            else
            {
                HandleHighLedge(hit);
            }
        }
        else
        {
            // 如果脚下没东西 或者 垂直速度大于0，执行离开地面的函数
            // 如：人物在跳跃 or 被吹上升
            ExitGround();
        }
    }
    
    // 接触了要做什么
    protected virtual void HandleContacts()
    {
        // 这里获取到和当前实体接触的所有的碰撞体的数组
        var overlaps = OverlapEntity(m_contactBuffer);
        
        for (int i = 0; i < overlaps; i++)
        {
            // 如果 碰到的实体不是Trigger 且 碰撞的实体和自身的位置不同
            if (!m_contactBuffer[i].isTrigger && m_contactBuffer[i].transform != transform)
            {
                // 那他们就接触了，这里直接去看OnContact是如何写的
                OnContact(m_contactBuffer[i]);
                
                // 接触完了我们就需要拿到它的监听，这是一个接口，有同样行为的都会被获取到这里，
                // 我们知道我们现在只做了一个ItemBox继承了这个接口，如果以后添加了新的东西，那么在同时接触它们的时候，就要把它们的接触后发生的功能全部开启
                var listeners = m_contactBuffer[i].GetComponents<IEntityContact>();
                foreach (var contact in listeners)
                {
                    // 触发实体的接触，这是我们早就实现的函数。虽然现在只有一个ItemBox有这个功能。ItemBox中只做了它被碰到触发了要做什么，这里做的是判断人如何去触发它。
                    contact.OnEntityContact((T)this);
                }

                // 最后这里我们要改一下碰到东西后实体的速度，还记得课程中顶箱子浮在半空的bug吗，就在这里解决。
                // 判断 被碰撞的底部是否 大于 去碰撞实体的头部
                if (m_contactBuffer[i].bounds.min.y > controller.bounds.max.y)
                {
                    // 就是说如果在下面去顶，就要把速度设置为0，不能让它在往上飞了。
                    // 这里取小值的时候，你可以想象一下如果我在头顶放了个弹簧，那是不是要加速下落呢？
                    verticalVelocity = Vector3.Min(verticalVelocity, Vector3.zero);
                }
            }
        }
    }
    
    // 检测每帧的移动量
    protected virtual void HandlePosition()
    {
        positionDelta = (position - lastPosition).magnitude;
        lastPosition = position;

    }

    protected virtual void EnterRail(SplineContainer rails)
    {
        // 进入轨道时要求不在轨道上
        if (!onRails)
        {
            onRails = true;
            // 获取到轨道
            this.rails = rails;
            entityEvents.OnRailEnter?.Invoke();
        }
    }

    public virtual void ExitRail()
    {
        if (onRails)
        {
            onRails = false;
            entityEvents.OnRailExit?.Invoke();
        }
    }
    
    
    protected virtual void EnterGround(RaycastHit hit)
    {
        // 不在地面上才能落地
        if (!isGrounded)
        {
            // 记录碰撞到的东西，在上面声明
            groundHit = hit;
            // 更改落地状态
            isGrounded = true;
            
            // 发送落地事件
            entityEvents.OnGroundEnter?.Invoke();
        }
    }

    protected virtual void ExitGround()
    {
        // 如果在地面上，我们要让它离开地面
        if (isGrounded)
        {
            // 所以设成false
            isGrounded = false;
            // 角色飞到了空中，那它肯定不会有父对象，直接设置为空
            transform.parent = null;
            // 记录一下上次在地面上的时间是什么时候
            lastGroundTime = Time.time;
            // 垂直速度应该大于0，小于0就取0
            // 这里又是为啥呢？因为你要离开地面了，垂直速度还是向下的，你怎么离开，只能向上或者为0时才有可能离开地面，即使是从悬崖掉下去，垂直速度一开始还是为0
            verticalVelocity = Vector3.Max(verticalVelocity, Vector3.zero);
            
            // 调用实体事件，实体离开地面的时候发送事件，这里我们没有定义，请看下个代码块。
            entityEvents.OnGroundExit?.Invoke();
        }
    }

    
    // 检测是否落地
    protected virtual bool EvaluateLanding(RaycastHit hit)
    {
        // hit.point 是 世界空间中射线命中碰撞体的撞击点。
        // 工具函数，
        // 判断： 射线碰撞点是否在台阶偏移点下方 && 射线碰撞点的法线向量 与 y轴正方向的夹角是否小于角色控制器的坡度限制
        // 应用： 判断能否跨越台阶 && 判断角色着陆时所在地面的坡度是否在可接受范围内
        return IsPointUnderStep(hit.point) && Vector3.Angle(hit.normal, Vector3.up) < controller.slopeLimit;
    }

    protected virtual void HandleSlopeLimit(RaycastHit hit)
    {
    }

    // 处理实体碰到高边缘时的情况，如 高于角色步高的台阶、坡度太陡的地面
    protected virtual void HandleHighLedge(RaycastHit hit)
    {
        // 空着先不写，让子类实现
    }
    
    protected virtual void UpdateGround(RaycastHit hit)
    {
        // 更新地面，设定实体的父节点为Platform类型的东西。
        if (isGrounded)
        {
            groundHit = hit;
            groundNormal = groundHit.normal;
            groundAngle = Vector3.Angle(Vector3.up, groundHit.normal);
            localSlopeDirection = new Vector3(groundNormal.x, 0, groundNormal.z).normalized;
            transform.parent = hit.collider.CompareTag(GameTags.Platform) ? hit.transform : null;
        }
    }
    
    protected virtual void OnContact(Collider other)
    {
        if (other)
        {
            // 接触时根据各个状态要做出不同的反应，这里需要在EntityStateManager中实现
            states.Contact(other);
        }
    }
    
    protected virtual void InitializeCollider()
    {
        m_collider = gameObject.AddComponent<CapsuleCollider>();
        m_collider.height = controller.height;
        m_collider.radius = controller.radius;
        m_collider.center = controller.center;
        m_collider.isTrigger = true;
        m_collider.enabled = false;
    }
    
    protected virtual void InitializeRigidbody()
    {
        // 初始化刚体，当在导轨上时，要加上这个
        m_rigidbody = gameObject.AddComponent<Rigidbody>();
        m_rigidbody.isKinematic = true;
    }
    
    public virtual void UseCustomCollision(bool value)
    {
        // 首先停掉角色控制器，这里面的碰撞我们就不用了，相反关闭自定义碰撞的时候要开启
        controller.enabled = !value;

        if (value)
        {
            // 重新初始化碰撞体和刚体
            InitializeCollider();
            InitializeRigidbody();
        }
        else // 否则就是销毁掉自定义的碰撞体和刚体
        {
            Destroy(m_collider);
            Destroy(m_rigidbody);
        }
    }
    
    public virtual void Accelerate(Vector3 direction, float turningDrag, float acceleration, float topSpeed)
    {
        // 同样的，由于算这些数据很费劲啊，如果输入的移动方向无效的话就不要算了

        // 要注意的是，一层一层往上看，我们传进来的 ___这个direction是个单位向量___，而且它的y值是0，也就是说它实际上是我们要达到的目标朝向。
        // 但是我们就一定要转到direction所指的方向去吗？
        // 不是的，我们只是目标是这个方向，然后给人物这个方向的加速度，让人物自己去转动，一旦我们的输入停止，加速度就不加了，这样它就可以平滑的转向移动了。

        if (direction.sqrMagnitude > 0)
        {
            // 这个speed是direction与侧向速度的点积，很容易发现两个向量的y值都是0，所以得到的speed实际上是xz面上这两个向量夹角的余弦值。
            // 这个余弦值 如果 等于-1，说明这两个向量方向相反，如果等于1，则说明它们方向相同，如果等于0，则说明是垂直的。
            // 这个lateralVelocity是侧向速度，它的方向代表惯性的方向，它的模长代表在这个方向上的速度。
            // 同理，speed 看作是 direction 的有效速度值（速率）
            var speed = Vector3.Dot(direction, lateralVelocity);
            
            // 我这里没跟课程一样，我把这个变量命名为newVelocity，不要跟我们在类里声明的velocity重名，目的是方便理解这个velocity到底是什么东西。光说这个速率太朦胧太模糊了。
            // 我们这个新变量很容易看出来就是：传入的方向向量 * 算出的余弦值 实际上就是往这个方向加了长度。
            // 那你很容易看出来，direction是单位向量，乘以speed，也就是说newVelocity就是在输入方向上的速度，它的模长代表它在这个方向上的速度值。
            // 假设我们要转个小弯，那这个newVelocity实际上就是我们在新的方向上获得的速度向量。
            var newVelocity = direction * speed;
            // 这就很简单了，就是算了一个新向量出来，因为你毕竟要转向到新的方向上去，你得有个反方向调整，克服惯性，所以是 lateralVelocity - newVelocity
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
    
    public virtual void FaceDirection(Vector3 direction)
    {
        // 如果方向确实存在
        if (direction.sqrMagnitude > 0)
        {
            // 计算出转向四元数
            var rotation = Quaternion.LookRotation(direction, Vector3.up);
            // 应用到物体上
            transform.rotation = rotation;
        }
    }
    
    public virtual void FaceDirection(Vector3 direction, float degreesPerSpeed)
    {
        // 如果侧向速度不为0
        if (direction.sqrMagnitude > 0)
        {
            // 获取当前的朝向，注意这里是四元数
            var rotation = transform.rotation;
            // 我们要让他平滑的转动，那就要算出每帧的转动角度，这里用转动速度 * 每帧时间（单位：秒）
            var rotationDelta = degreesPerSpeed * Time.deltaTime;
            // 目标方向就是我们侧向速度的方向，因为平滑转动要随着侧向速度的改变而改变，所以让他绕y轴正方向进行旋转。
            var target = Quaternion.LookRotation(direction, Vector3.up);
            
            // 这里真正的让他转起来，让当前朝向朝着目标朝向每帧转动rotationDelta的角度进行旋转。
            transform.rotation = Quaternion.RotateTowards(rotation, target, rotationDelta);
        }
    }
    
    public virtual void Decelerate(float deceleration)
    {
        // 这是每帧要减掉的速度，根据动量定理 mv = ft，又因为是CharacterController，所以不考虑m
        var delta = deceleration * decelerationMultiplier * Time.deltaTime;
        
        // 让侧向速度的模长减少delta，相信你看了前面的文档对这些向量的解释，到这里已经不需要再赘述了。
        lateralVelocity = Vector3.MoveTowards(lateralVelocity, Vector3.zero, delta);
    }
    
    public virtual void SnapToGround(float force)
    {
        // 如果在地上 且 垂直速度小等于0
        if (isGrounded && verticalVelocity.y <= 0)
        {
            // 给垂直速度一个向下的值
            verticalVelocity = Vector3.down * force;
        }
    }

    public virtual void Gravity(float gravity)
    {
        if (!isGrounded)
        {
            verticalVelocity += Vector3.down * gravity * gravityMultiplier * Time.deltaTime;
        }
    }
}