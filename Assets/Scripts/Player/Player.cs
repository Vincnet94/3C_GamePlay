using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity<Player>
{
    public PlayerEvents playerEvents;
    
    public PlayerInputManager inputs { get; protected set; }
    public PlayerStatsManager stats { get; protected set; }
    public Health health { get; protected set; }
    public Pickable pickable { get; protected set; }    // 捡起的箱子是谁
    
    public int jumpCounter { get; protected set; }  // 这是跳跃计数器
    public bool holding { get; protected set; }     // 这个属性判断人物是不是在举东西
    public bool onWater { get; protected set; }
    public int airSpinCounter { get; protected set; }    // 在空中时攻击的次数
    
    public Transform pickSlot;  // 捡起箱子的父节点
    
    protected Vector3 m_respawnPosition;
    protected Quaternion m_respawnRotation;
    
    protected virtual void InitializedInputs() => inputs = GetComponent<PlayerInputManager>();
    protected virtual void InitializedStats() => stats = GetComponent<PlayerStatsManager>();
    protected virtual void InitializeTag() => tag = GameTags.Player;
    protected virtual void InitializeHealth() => health = GetComponent<Health>();
    
    protected virtual void InitializeRespawn()
    {
        // 记录角色的重生位置
        m_respawnPosition = transform.position;
        m_respawnRotation = transform.rotation;
    }

    protected override void Awake()
    {
        base.Awake();
        InitializedInputs();
        InitializedStats();
        InitializeTag();
        InitializeHealth();
        InitializeRespawn();
        
        entityEvents.OnGroundEnter.AddListener(() =>
        {
            ResetAirSpins();

        });
    }
    
    public virtual void ResetAirSpins() => airSpinCounter = 0;
    
    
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
        Decelerate(stats.current.friction);
    }
    
    public virtual void SnapToGround()
    {
        // 贴合地面
        SnapToGround(stats.current.snapForce);
    }

    public virtual void Gravity()
    {
        // 当人物不在地面上 且 垂直速度 大于 -重力最高速度时
        // 因为你往下掉的时候，是向y轴负方向移动的，所以实际上是这个下落速度还没达到最高速度的时候
        if (!isGrounded && verticalVelocity.y > -stats.current.gravityTopSpeed)
        {
            // 获取到垂直速度
            var speed = verticalVelocity.y;
            // 如果当前垂直速度是大于0的，也就是说还在向上运动的时候，我们给他施加重力，否则施加下落的力。
            // 如：人物跳跃时，会获得一个向上的初始速度，那么受到常规重力；当角色达到最高点后，开始向下掉落，会受到更大的重力作用
            var force = verticalVelocity.y > 0 ? stats.current.gravity : stats.current.fallGravity;
            
            // 让 speed 减去施加的力*每帧的时间，实际上就是减小速度。
            // 为什么这里的速度 可以与力 参与运算，根据动量定理 mv = ft，又因为是CharacterController，所以不考虑m
            speed -= force * gravityMultiplier * Time.deltaTime;
            // 限制一下速度，不能高于下落的最高速度。
            speed = Mathf.Max(speed, -stats.current.gravityTopSpeed);
            
            // 把速度值应用
            verticalVelocity = new Vector3(0, speed, 0);
        }
    }
    
    public virtual void Fall()
    {
        if (!isGrounded)
        {
            // 它只管切换状态，具体怎么掉落我们再到Fall状态里面设计
            states.Change<FallPlayerState>();
        }
    }
    
    protected override bool EvaluateLanding(RaycastHit hit)
    {
        return base.EvaluateLanding(hit) && !hit.collider.CompareTag(GameTags.Spring); 
    }
    
    public virtual void Jump()
    {
        // 能不能二级跳（多级跳），首先判断跳跃计数器是不是大于0，并且 跳跃次数要小于设定的最多跳跃次数
        var canMultiJump = (jumpCounter > 0) && (jumpCounter < stats.current.multiJumps);
        // 能不能土狼时间，土狼时间是指在人物离开平台后还能进行操控的那段时间。
        // 如果没有进行过跳跃 并且 当前的时间 小于 上次在地面上的时间（如果在地面上这个值会一直更新） + 土狼时间
        var canCoyoteJump = (jumpCounter == 0) && (Time.time < lastGroundTime + stats.current.coyoteJumpThreshold);
        
        // 在地面上时 或 能多级跳 或 在土狼时间，那就能跳起来
        if ((isGrounded || canMultiJump || canCoyoteJump) && !holding) // 改这个判断条件，holding的时候不能跳
        {
            // 还记得我们如何用代码检测InputAction吗
            if (inputs.GetJumpDown())
            {
                // 按下跳跃键就跳
                Jump(stats.current.maxJumpHeight);
            }
        } 

        // 如果 松开跳跃键 且 跳跃次数大于0 且 垂直速度大于设定最小跳跃高度
        if (inputs.GetJumpUp() && jumpCounter > 0 && verticalVelocity.y > stats.current.minJumpHeight)
        {
            // 重置垂直速度
            verticalVelocity = Vector3.up * stats.current.minJumpHeight;
        }
    }
    // 该怎么让人物跳呢？
    public virtual void Jump(float height)
    {
        // 首先让跳跃次数+1
        jumpCounter++;
        // 给人物向上的垂直速度
        verticalVelocity = Vector3.up * height;
        
        // 切换到掉落状态，因为你已经要跳起来了
        states.Change<FallPlayerState>();
        
        // 发送跳跃事件
        playerEvents.OnJump?.Invoke();
    }

    public virtual void Spin()
    {
        // 能不能在空中攻击 要靠 这些条件判断
        var canAirSpin = (isGrounded || stats.current.canAirSpin) && airSpinCounter < stats.current.allowedAirSpinCount;
        // 如果 能攻击 && 能在空中攻击 && 没有挂载墙上 && 检测到攻击输入
        if (stats.current.canSpin && canAirSpin && !holding && inputs.GetSpinDown())
        {
            // 如果不在地面上，那就给空中攻击次数+1
            if (!isGrounded)
            {
                airSpinCounter++;
            }
            // 切换到攻击状态
            states.Change<SpinPlayerState>();
            
            playerEvents.OnSpin?.Invoke();
        }
    }
    
    // 有时候切换了状态，还是需要向前挪动一些距离的
    public virtual void AccelerateToInputDirection()
    {
        // 以摄像机方向为准，向前挪动一些距离（1长度）
        var inputDirection = inputs.GetMovementCameraDirection();
        Accelerate(inputDirection);
    }
    
    // 在顶到物体的时候，仅仅把速度设置为0就足够了吗？有没有可能这个被顶的物体也得运动呢  (反向推力)
    public virtual void PushRigidbody(Collider other)
    {
        // 如果 这个被顶的物体的最高点不在台阶偏移量之下 且 能够尝试获取到这个被顶物体的刚体
        if (!IsPointUnderStep(other.bounds.max) && other.TryGetComponent(out Rigidbody otherRigidbody))
        {   
            // 如果没有刚体则说明这个物体是固定在场景中的，不能被推动
            // 计算推力
            var force = lateralVelocity * stats.current.pushForce;
            // 给被顶的物体增加速度，越重加的速度越少（越难被推动）
            otherRigidbody.velocity += force / otherRigidbody.mass * Time.deltaTime;
        }
    }
    
    public virtual void Throw()
    {
        // 拿着东西的时候才能扔
        if (holding)
        {
            // 扔要有个力，力的大小和人物的速度有关
            var force = lateralVelocity.magnitude * stats.current.throwVelocityMultiplier;
            // 调用物品的释放方法
            pickable.Release(transform.forward, force);
            pickable = null;
            holding = false;
            playerEvents.OnThrow?.Invoke();
        }
    }
    
    public override void ApplyDamage(int amount, Vector3 origin)
    {
        // 如果 还有血量 且 不在这个受伤之后的无敌时间内
        if (!health.isEmpty && !health.recovering)
        {
            // 扣血
            health.Damage(amount);
            
            // 受伤了要改变人物的方向，需要面对这个危险物，那就算出这个伤害方向
            var damageDir = origin - transform.position;
            damageDir.y = 0;
            damageDir = damageDir.normalized;
            // 让玩家朝向这个危险物，这个函数和我们之前写的不一样
            FaceDirection(damageDir);
            
            // 重置 速度
            lateralVelocity = -transform.forward * stats.current.hurtBackwardsForce;
            // 如果 不是在水上受到伤害的
            if (!onWater)
            {
                // 修改垂直速度
                verticalVelocity = Vector3.up * stats.current.hurtUpwardsForce;
                // 改变为受击状态
                states.Change<HurtPlayerState>();
            }
            
            // 发送受伤事件
            playerEvents.OnHurt?.Invoke();
            
            // 如果血空了，那就要死了
            if (health.isEmpty)
            {
                Throw();
                playerEvents.OnDie?.Invoke();
            }
        }
    }
    
    public virtual void Respawn()
    {
        // 复活了血量就重置了
        health.Reset();
        // 重置角色的位置
        transform.SetPositionAndRotation(m_respawnPosition, m_respawnRotation);
        // 重生了肯定就改变到 idle 状态
        states.Change<IdlePlayerState>();
    }
    
    public virtual void SetRespawn(Vector3 position, Quaternion rotation)
    {
        m_respawnPosition = position;
        m_respawnRotation = rotation;
    }
    
    public virtual void StompAttack()
    {
        // 如果 不在地面 且 没有抓在墙上 且 能重击 且 检测到重击输入
        if (!isGrounded && !holding && stats.current.canStompAttack && inputs.GetStompDown())
        {
            states.Change<StompPlayerState>();
        }
    }

    public virtual void PickAndThrow()
    {
        // 如果 能捡起东西 且 检测到按下拾取键
        if (stats.current.canPickUp && inputs.GetPickAndDropDown())
        {
            // 如果没有捡起东西
            if (!holding)
            {
                // 检测自己前方拾取距离内是否有东西
                if (CapsuleCast(transform.forward, stats.current.pickDistance, out var hit))
                {
                    // 如果有东西看看是否是可以捡起的东西
                    if (hit.transform.TryGetComponent(out Pickable pickable))
                    {
                        // 如果是就捡起
                        PickUp(pickable);
                    }
                }
            }
            else // 如果捡起了东西就丢掉
            {
                Throw();
            }
        }
    }

    public virtual void PickUp(Pickable pickable)
    {
        // 如果没有在捡起东西 且 （在地面上 或 可以在空中捡起东西）
        if (!holding && (isGrounded || stats.current.canPickUpAir))
        {
            // 捡起
            holding = true;
            this.pickable = pickable;
            // 调用物品的被捡起函数
            pickable.Pick(pickSlot);
            // 捡起的东西要重新生成时，需要给它加一个监听函数
            pickable.OnRespawn.AddListener(RemovePickable);
            playerEvents.OnPickUp?.Invoke();
        }
    }

    public virtual void RemovePickable()
    {
        // 如果在捡起的状态下箱子重新生成了，所以就要把手里的东西置空
        if (holding)
        {
            pickable = null;
            holding = false;
        }
    }

}
