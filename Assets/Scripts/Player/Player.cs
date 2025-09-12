using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity<Player>
{
    public PlayerEvents playerEvents;
    
    public Transform pickSlot;  // 捡起箱子的父节点
    public Transform skin;   // 这就是角色的模型，在攀爬的时候要控制它的偏移
    
    protected Vector3 m_respawnPosition;
    protected Quaternion m_respawnRotation;
    
    // 在Player中，可以记录一下skin的原始位置，但不记录也是无妨的，因为我们设置的都是初始值
    protected Vector3 m_skinInitPosition;
    protected Quaternion m_skinInitRotation;
    
    protected const float k_waterExitOffset = 0.25f;    // 离开水面的偏移量
    protected readonly float m_slopingGroundAngle = 20f;
    
    public PlayerInputManager inputs { get; protected set; }
    public PlayerStatsManager stats { get; protected set; }
    public Health health { get; protected set; }
    public Pickable pickable { get; protected set; }    // 捡起的箱子是谁
    public Collider water { get; protected set; }   // 记录一下到底在哪个水里面
    public Pole pole { get; protected set; }
    
    public bool holding { get; protected set; }     // 这个属性判断人物是不是在举东西
    public bool onWater { get; protected set; }
    public int jumpCounter { get; protected set; }  // 这是跳跃计数器
    public int airSpinCounter { get; protected set; }    // 在空中时攻击的次数
    public int airDashCounter { get; protected set; }
    public float lastDashTime { get; protected set; }
    public Vector3 lastWallNormal { get; protected set; }   // 上次蹬墙跳的方向
    
    public virtual bool isAlive => !health.isEmpty;
    public virtual bool canStandUp => !SphereCast(Vector3.up, originHeight, out _);     // 这里我没有第二次封装，感觉没什么必要
    
    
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
    public virtual void InitializeSkinTransform()
    {
        m_skinInitPosition = skin.localPosition;
        m_skinInitRotation = skin.localRotation;
    }

   
    
    public virtual void WaterAcceleration(Vector3 direction)
    {
        // 这就是按在水里的系数进行加速
        Accelerate(direction, stats.current.waterTurningDrag, stats.current.swimAcceleration, stats.current.swimTopSpeed);
    }

    public virtual void WaterFaceDirection(Vector3 direction)
    {
        // 按水里系数减速
        FaceDirection(direction, stats.current.waterRotationdDegree);
    }
    
    public virtual void EnterWater(Collider water)
    {
        // 进入水里，不在水里且血量没空的时候，才能进去
        if (!onWater && !health.isEmpty)
        {
            onWater = true;
            // 手里不能拿东西
            Throw();
            this.water = water;
            states.Change<SwimPlayerState>();
        }
    }

    public virtual void ExitWater()
    {
        if (onWater)
        {
            onWater = false;
        }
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
        
        if (inputs.GetRunUp())
        {
            lateralVelocity = Vector3.ClampMagnitude(lateralVelocity, topSpeed);
        }
    }
    
    // 有时候切换了状态，还是需要向前挪动一些距离的
    public virtual void AccelerateToInputDirection()
    {
        // 以摄像机方向为准，向前挪动一些距离（1长度）
        var inputDirection = inputs.GetMovementCameraDirection();
        Accelerate(inputDirection);
    }
    
    public virtual void FaceDirectionSmooth(Vector3 direction)
    { 
        // 要注意这个direction实际上是lateralVelocity
        FaceDirection(direction, stats.current.rotationDegree);
    }
    
    public virtual void Decelerate()
    {
        // 我们既然要刹车了，刹车总得有个力的大小吧。
        // 所以我们需要定义这个deceleration，这是刹车的反向速度，到时候和侧向速度进行抵消。
        Decelerate(stats.current.deceleration);
    }
    
    public virtual void Friction()
    {
        if (OnSlopingGround())
            Decelerate(stats.current.slopeFriction);
        else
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
    
    public virtual void Jump()
    {
        // 能不能二级跳（多级跳），首先判断跳跃计数器是不是大于0，并且 跳跃次数要小于设定的最多跳跃次数
        var canMultiJump = (jumpCounter > 0) && (jumpCounter < stats.current.multiJumps);
        // 能不能土狼时间，土狼时间是指在人物离开平台后还能进行操控的那段时间。
        // 如果没有进行过跳跃 并且 当前的时间 小于 上次在地面上的时间（如果在地面上这个值会一直更新） + 土狼时间
        var canCoyoteJump = (jumpCounter == 0) && (Time.time < lastGroundTime + stats.current.coyoteJumpThreshold);
        
        // 在地面上时 或 能多级跳 或 在土狼时间，那就能跳起来
        if ((isGrounded || onRails || canMultiJump || canCoyoteJump) && !holding) // 改这个判断条件，holding的时候不能跳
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
    
    public virtual void DirectionalJump(Vector3 direction, float height, float distance)
    {
        // 蹬墙跳了，次数+1
        jumpCounter++;
        // 垂直速度增加
        verticalVelocity = Vector3.up * height;
        // 水平速度按照方向增加
        lateralVelocity = direction * distance;
        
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

    
    // 边缘检测，两个参数是最大向前检测距离和最大向下检测距离，不在这个范围内说明不能成功扒在物体边缘
    protected virtual bool DetectingLedge(float forwardDistance, float downwardDistance, out RaycastHit ledgeHit)
    {
        // 接触偏移量 是 默认接触偏移量 + 每帧位置移动量
        var contactOffset = Physics.defaultContactOffset + positionDelta;
        // 边缘最大距离 是 角色胶囊体半径 + 传入的向前检测最大距离
        var ledgeMaxDistance = radius + forwardDistance;
        // 边缘高度偏移 是 身高的一半 + 接触偏移量
        var ledgeHeightOffset = height * 0.5f + contactOffset;
        // 向上偏移 是 方向向上，长度为边缘高度偏移的向量
        var upwardOffset = transform.up * ledgeHeightOffset;
        // 向前偏移 是 方向向前，长度为边缘最大距离的向量
        var forwardOffset = transform.forward * ledgeMaxDistance;
        
        // 如果 从头顶向前方发射的射线检测到物体了（说明头顶还没高过物体边缘）
        if (Physics.Raycast(position + upwardOffset, transform.forward, ledgeMaxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
        // 或者 从 面前向上发射的射线检测到物体了（说明头顶上有东西挡住了）
        || Physics.Raycast(position + forwardOffset * 0.01f, transform.up, ledgeHeightOffset, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            // 那就不能悬挂
            ledgeHit = new RaycastHit();
            return false;
        }
        
        // 否则 从 头顶前方 向下发射一条射线，检测物体的上面，能碰到就说明可以挂，碰不到就挂不了
        var origin = position + upwardOffset + forwardOffset;
        var distance = downwardDistance + contactOffset;

        return Physics.Raycast(origin, Vector3.down, out ledgeHit, distance, stats.current.ledgeHangingLayer, QueryTriggerInteraction.Ignore);
    }
    // 边缘悬挂的检测
    public virtual void LedgeGrab()
    {
        // 当 角色可以挂在边缘时 且 角色已经在向下掉落了 且 手里没拿东西
        if (stats.current.canLedgeHang && velocity.y < 0 && !holding
        // 且 状态机里面包含悬挂状态
        && states.ContainsStateOfType(typeof(LedgeHangingPlayerState)) 
        // 且 边缘检测成功
        && DetectingLedge(stats.current.ledgeMaxForwardDistance, stats.current.ledgeMaxDownwardDistance, out var hit))
        {
            // 如果 边缘检测返回的物体是胶囊形 或 球形 的碰撞体，那就不能抓在上面，要滑下去
            if (!(hit.collider is CapsuleCollider) && !(hit.collider is SphereCollider))
            {
                // 否则就是能挂了
                // 边缘的最大距离 是 角色胶囊体半径 + 最大向前距离
                var ledgeDistance = radius + stats.current.ledgeMaxForwardDistance;
                // 侧向偏移 是 角色面朝向方向，长度为ledgeDistance的向量
                var lateralOffset = transform.forward * ledgeDistance;
                // 纵向偏移 是 向下的方向，长度为身高的一半
                var verticalOffset = Vector3.down * height * 0.5f - center;
                // 速率归零
                velocity = Vector3.zero;
                // 父节点设置为要挂上去的物体，如果这个物体不是Platform，那就不设置父对象
                transform.parent = hit.collider.CompareTag(GameTags.Platform) ? hit.transform : null;
                // 角色位置 移动到 射线监测点 减去 侧向偏移 加上 纵向偏移的位置
                // 这是将角色先挪到一个合适的位置，进入悬挂状态后要进行射线判断
                transform.position = hit.point - lateralOffset + verticalOffset;
                
                states.Change<LedgeHangingPlayerState>();
                playerEvents.OnLedgeGrabbed?.Invoke();
            }
        }
    }

    public virtual void ResetJumps() => jumpCounter = 0;
    
    public virtual void SetSkinParent(Transform parent)
    {
        if (skin)
        {
            skin.parent = parent;
        }
    }
    
    public virtual void ResetSkinParent()
    {
        if (skin)
        {
            skin.parent = transform;
            skin.localPosition = m_skinInitPosition;
            skin.localRotation = m_skinInitRotation;
        }
    }
    
    public virtual void StartGrind()
    {
        states.Change<RailGrindPlayerState>();
    }

    public virtual void Backflip(float force)
    {
        // 能后空翻 且 手里没拿东西
        if (stats.current.canBackflip && !holding)
        {
            // 设定角色的速度
            verticalVelocity = Vector3.up * stats.current.backflipJumpHeight;
            lateralVelocity = -transform.forward * force;
            
            // 切换到后空翻状态
            states.Change<BackflipPlayerState>();
            playerEvents.OnBackflip?.Invoke();
        }
    }

    public virtual void SetJumps(int amount) => jumpCounter = amount;
    // 后空翻自己的位移行为
    public virtual void BackflipAcceleration()
    {
        var direction = inputs.GetMovementCameraDirection();
        Accelerate(direction, stats.current.backflipTurningDrag, stats.current.backflipAirAcceleration, stats.current.backflipTopSpeed);
    }
    
    public virtual void ResizeCollider(float height)
    {
        // 重新计算碰撞体高度，并重新计算碰撞体中心
        var delta = height - this.height;
        controller.height = height;
        controller.center += Vector3.up * delta * 0.5f;
    }
   
    
    public virtual void CrawlingAccelerate(Vector3 direction)
    {
        Accelerate(direction, stats.current.crawlingTurningDrag, stats.current.crawlingAcceleration, stats.current.crawlingTopSpeed);
    }

    public virtual void AirDive()
    {
        // 什么时候能进入滑行状态，满足这一堆条件就可以
        if (stats.current.canAirDive && !isGrounded && !holding && inputs.GetAirDive())
        {
            states.Change<AirDivePlayerState>();
            playerEvents.OnAirDive?.Invoke();
        }
    }

    public virtual void RegularSlopeFactor()
    {
        // 在斜坡上走路判定用到的
        if (stats.current.applySlopeFactor)
        {
            SlopeFactor(stats.current.slopeUpwardForce, stats.current.slopeDownwardForce);
        }
    }
    
    public virtual void SlopeFactor(float upwardForce, float downwardForce)
    {
        // 斜坡滑行，如果不在地上 或者 不是在坡上，就不属于这个函数计算的内容
        if (!isGrounded || !OnSlopingGround())
        {
            return;
        }
        
        // 算一下斜面法线方向在垂直向上的方向上的投影长度，即垂直向上方向与斜面法线方向的点积
        var factor = Vector3.Dot(Vector3.up, groundNormal);
        // 要滑行的坡往上走就是 false，坡往下走就是 true
        var downwards = Vector3.Dot(localSlopeDirection, lateralVelocity) > 0;
        // 获取对应的倍乘系数
        var multiplier = downwards ? downwardForce : upwardForce;
        // 计算在坡度上面获取到的速度
        var delta = factor * multiplier * Time.deltaTime;
        
        // 按照下坡方向给速度，面朝上坡肯定获得负速度，要减速，面朝下坡就是正的
        lateralVelocity += localSlopeDirection * delta;
    }

    public virtual bool OnSlopingGround()
    {
        // 是不是在斜坡上，首先就是在地上，然后地面角大于设定值
        if (isGrounded && groundAngle > m_slopingGroundAngle)
        {
            // 发射射线检测，从角色本身出发，向下发射一条 height * 2f 长度的射线检测
            if (Physics.Raycast(transform.position, -transform.up, out var hit, height * 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                // 如果碰到东西了，检测一下坡度是否大于设定值，大于的话就是在斜坡上，否则不是
                return Vector3.Angle(hit.normal, Vector3.up) > m_slopingGroundAngle;
            }
            else // 没碰到说明坡度很大
            {
                return true;
            }
        }

        return false;
    }
    
    public virtual void Glide()
    {
        // 不在地上 按了滑翔伞的键 在下落 能打开滑翔伞
        if (!isGrounded && inputs.GetGlide() && verticalVelocity.y <= 0 && stats.current.canGlide)
        {
            states.Change<GlidingPlayerState>();
        }
    }
    
    public virtual void Dash()
    {
        // 什么时候能在空中冲刺？
        // 属性允许，人物不在地面，空中冲刺次数没达到上限
        var canAirDash = stats.current.canAirDash && !isGrounded && airDashCounter < stats.current.allowedAirDash;
        // 什么时候允许地面冲刺？
        // 属性允许，人物在地面，没有在冲刺冷却时间内
        var canGroundDash = stats.current.canGroundDash && isGrounded &&
                            Time.time - lastDashTime > stats.current.groundDashCoolDown;
        // 如果满足冲刺条件
        if (inputs.GetDashDown() && (canAirDash || canGroundDash))
        {
            // 不在地面时空中冲刺次数加一
            if (!isGrounded)
            {
                airDashCounter++;
            }

            lastDashTime = Time.time;
            states.Change<DashPlayerState>();
        }
    }
    
    public virtual void ResetAirSpins() => airSpinCounter = 0;
    public virtual void ResetAirDash() => airDashCounter = 0;

    public virtual void WallDrag(Collider other)
    {
        // 如果属性支持，在掉落中，手里没拿东西，碰到的物体不是刚体
        if (stats.current.canWallDrag && velocity.y <= 0 && !holding && !other.TryGetComponent<Rigidbody>(out _))
        {
            // 如果 向前发射胶囊体射线，检测是是规定layer中的东西 且 没有检测到边缘
            if (CapsuleCast(transform.forward, 0.25f, out var hit, stats.current.wallDragLayers) && !DetectingLedge(0.25f, height, out _))
            {
                // 如果碰到的物体时platform
                if (hit.collider.CompareTag(GameTags.Platform))
                {
                    // 设置父对象
                    transform.parent = hit.transform;
                }
                // 记录法线方向
                lastWallNormal = hit.normal;
                states.Change<WallDragPlayerState>();
            }
        }
    }
    
    public virtual void GrabPole(Collider other)
    {
        if (stats.current.canPoleClimb && velocity.y <= 0 && !holding && other.TryGetComponent(out Pole pole))
        {
            this.pole = pole;
            states.Change<PoleClimbingPlayerState>();
        }
    }
    
    protected override bool EvaluateLanding(RaycastHit hit)
    {
        return base.EvaluateLanding(hit) && !hit.collider.CompareTag(GameTags.Spring); 
    }
    
    protected override void HandleSlopeLimit(RaycastHit hit)
    {
        if (onWater) return;
    
        var slopeDirection = Vector3.Cross(hit.normal, Vector3.Cross(hit.normal, Vector3.up));
        slopeDirection = slopeDirection.normalized;
        controller.Move(slopeDirection * stats.current.slideForce * Time.deltaTime);
    }

    protected override void HandleHighLedge(RaycastHit hit)
    {
        if (onWater) return;
    
        var edgeNormal = hit.point - position;
        var edgePushDirection = Vector3.Cross(edgeNormal, Vector3.Cross(edgeNormal, Vector3.up));
        controller.Move(edgePushDirection * stats.current.gravity * Time.deltaTime);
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
            ResetJumps();
            ResetAirSpins();
            ResetAirDash();
        });
        
        entityEvents.OnRailEnter.AddListener(() =>
        {
            ResetJumps();
            ResetAirSpins();
            ResetAirDash();
            StartGrind();
        });
    }
    
    protected void OnTriggerStay(Collider other)
    {
        // 检测到在和Trigger接触时，看看是不是和水解除了
        if (other.CompareTag(GameTags.VolumeWater))
        {
            // 如果是和水接触且不在水里，且水已经包含玩家的位置了
            if (!onWater && other.bounds.Contains(unsizedPosition))
            {
                // 进入水里
                EnterWater(other);
            }
            else if (onWater) // 否则不在水里的时候
            {
                // 设定一个脱离的坐标
                var exitPoint = position + Vector3.down * k_waterExitOffset;
                // 不包含这个偏移坐标，就退出水里
                if (!other.bounds.Contains(exitPoint))
                {
                    ExitWater();
                }
            }
        }
    }
}
