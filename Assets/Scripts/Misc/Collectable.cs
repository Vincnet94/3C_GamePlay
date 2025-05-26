using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 可收集物必须有碰撞体才行
[RequireComponent(typeof(Collider))]
public class Collectable : MonoBehaviour
{
    [Header("General Settings")]
    public bool collectOnContact = true;        // 是否在接触时被收集
    public int times = 1;                       // 可被收集的次数
    public float ghostingDuration = 0.5f;       // 指定可收集物品的 “幽灵化” 持续时间。在这个时间段内，物品不能被收集，之后才可以被玩家收集
    public GameObject display;                  // 可收集物的模型，不管是金币还是什么道具都是一样的
    public AudioClip clip;                      // 吃金币音效
    public ParticleSystem particle;     
    
    [Header("Visibility Settings")]
    public bool hidden;                         // 是否初始时隐藏
    public float quickShowHeight = 2f;          // 隐藏的可收集物品被触发显示时，它向上移动的高度
    public float quickShowDuration = 0.25f;     // 隐藏的可收集物品快速显示的持续时间
    public float hideDuration = 0.5f;           // 隐藏的可收集物品在显示后再次隐藏的延迟时间

    [Header("Life Time Settings")] 
    public bool hasLifeTime;                    // 是否有生命周期。如果设置为true，物品会在一定时间后自动消失
    public float lifeTimeDuration = 5f;
    
    [Header("Physics Settings")]
    public bool usePhysics;                     // 是否使用物理模拟。如果设置为true，物品会受到重力和碰撞的影响
    public float collisionRadius = 0.5f;
    public float gravity = 15f;                 // 受到的重力大小。值越大，物品下落得越快public float collisionRadius = 0.5f;
    public float bounciness = 0.98f;            // 弹性系数。当物品与其他物体碰撞时，碰撞后的速度会乘以这个系数，模拟弹性碰撞
    public float maxBounceYVelocity = 10f;      // 在垂直方向上的最大反弹速度
    public float minForceToStopPhysics = 3f;    // 当垂直速度小于这个值时，停止物理模拟。这可以防止物品在地面上无限弹跳。
    public bool randomizeInitialDirection = true;
    public Vector3 initialVelocity = new Vector3(0, 12, 0); // 初始速度向量。如果randomizeInitialDirection为true，物品会以这个速度向量为基础，随机改变方向。
    public AudioClip collisionClip;             // 撞墙音效
    
    [Space(15)] 
    public UnityEvent<Player> onCollect;
    
    protected AudioSource m_audio;
    protected Collider m_collider;
    
    protected bool m_vanished;                  // 是否已经消失。当物品被收集或生命周期结束时，这个值会被设置为true。
    protected bool m_ghosting = true;           // 是否处于 “幽灵化” 状态。在 “幽灵化” 期间，物品不能被收集。
    protected float m_elapsedGhostingTime;      // 处于 “幽灵化” 状态的时间。当这个时间超过ghostingDuration时，“幽灵化” 状态结束，物品可以被收集。
    protected float m_elapsedLifeTime;          // 已经存在的时间。如果hasLifeTime为true，当这个时间超过lifeTimeDuration时，物品会自动消失
    protected Vector3 m_velocity;

    protected const int k_verticalMinRotation = 0;      // 前缀k 表示常量
    protected const int k_verticalMaxRotation = 30;
    protected const int k_horizontalMinRotation = 0;
    protected const int k_horizontalMaxRotation = 360;

    // 初始化音效
    protected virtual void InitializeAudio()
    {
        // 试试能不能拿到音效组件，拿不到就给他添加一个
        if (!TryGetComponent(out m_audio))
        {
            m_audio = gameObject.AddComponent<AudioSource>();
        }
    }
    
    // 初始化可收集物的碰撞体
    protected virtual void InitializeCollider()
    {
        // 我们就获取到挂载这个脚本的可收集物的碰撞体
        m_collider = GetComponent<Collider>();
        // 设置它为Trigger，因为你不能和player进行实体碰撞，既然要吃这个东西，和触发器碰撞到就行了
        m_collider.isTrigger = true;
    }
    
    // 初始化位置
    protected virtual void InitializeTransform()
    {
        // 让它在世界坐标下
        transform.parent = null;
        // 对象与世界轴或父轴完全对齐，也就是说归零它的旋转。
        transform.rotation = Quaternion.identity;
    }
    
    // 初始化展示
    protected virtual void InitializeDisplay()
    {
        // 如果它是藏在箱子里的，hidden = true，那就让它失活
        // 如果它不在箱子里，那就让它显示
        display.SetActive(!hidden);
    }
    
    // 初始化速率
    protected virtual void InitializeVelocity()
    {
        // 金币被从箱子里面顶出来的时候肯定有一个向上的速度，所以初始化了这个initialVelocity是带有初始值的，如果后期设计了向别的方向飞的可收集物，还可以在Unity中修改它
        // 那既然要向上飞，方向自然要向上，获取向上的单位向量
        var direction = initialVelocity.normalized;
        // 你要向上飞就得有个向上的力，正好就是速率的模长
        var force = initialVelocity.magnitude;
        // 为了让金币飞出来的更加有张力，我们每次顶出来的时候要有一些旋转上的偏移，即你不能让每次金币飞出来的动作都一样吧
        // 所以这里设置一个属性，判断让不让它随机旋转
        if (randomizeInitialDirection)
        {
            // 如果让随机旋转，那就旋转值设个随机数
            var randomZ = UnityEngine.Random.Range(k_verticalMinRotation, k_verticalMaxRotation);
            var randomY = UnityEngine.Random.Range(k_horizontalMinRotation, k_horizontalMaxRotation);
            direction = Quaternion.Euler(0, 0, randomZ) * direction;       // direction 沿z轴旋转，相当于竖直方向旋转
            direction = Quaternion.Euler(0, randomY, 0) * direction;       // direction 沿Y轴旋转，相当于水平方向旋转
            // 要注意的是随机的旋转改变了金币飞出后运动的方向
        }
        
        // 设置金币的速率，让金币随机的飞向不同的方向
        m_velocity = direction * force;
    }

     // 收集函数，还记得我们在ItemBox里面写的Collect吗，如果金币处于在能收集的状态，就要收集它，这里实现具体的逻辑
    public virtual void Collect(Player player)
    {
        // 要收集金币，首先它不能是消失了
        // ghosting 就是在金币从箱子里面爆出来的时候不要立刻能够吃到，直到ghosting结束了才能吃到
        if (!m_vanished && !m_ghosting)
        {
            // 如果是没藏起来的
            if (!hidden)
            {
                // 直接消失
                Vanish();
                // 播放特效（如果有的话）
                if (particle != null)
                {
                    particle.Play();
                }
            }
            else // 如果藏起来了
            {
                // 开启携程展示金币最后的动作
                StartCoroutine(QuickShowRoutine());
            }
            
            // 开启携程 不管金币隐藏还是显示，都能收集金币
            StartCoroutine(CollectRoutine(player));
        }
    }
    
    protected virtual IEnumerator CollectRoutine(Player player)
    {
        // 假如你一次要收集多个东西的时候，就需要循环收集，目前这里只收集一个，所以 times 是 1
        for (int i = 0; i < times; i++)
        {
            m_audio.Stop();
            m_audio.PlayOneShot(clip);
            
            onCollect?.Invoke(player);
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    protected virtual IEnumerator QuickShowRoutine()
    {
        // 流逝时间
        var elapsedTime = 0f;
        // 保存金币的位置
        var initializePosition = transform.position;
        // 设定金币要到什么地方去
        var targetPosition = initializePosition + Vector3.up * quickShowHeight;
        
        // 让金币激活
        display.SetActive(true);
        // 关掉金币的碰撞体
        m_collider.enabled = false;
        
        // 当 流逝时间 小于 展示时间 的时候
        while (elapsedTime < quickShowDuration)
        {
            // 算一下展示的进度
            var t = elapsedTime / quickShowDuration;
            // 让金币朝着目标方向插值移动，每次移动的比例由展示进度控制
            transform.position = Vector3.Lerp(initializePosition, targetPosition, t);
            // 让流逝时间增加
            elapsedTime += Time.deltaTime;
            // 每轮执行一下
            yield return null;
        }
        
        // while循环结束后，调整金币坐标到目标点
        transform.position = targetPosition;
        
        // 等待 hideDuration 时间
        yield return new WaitForSeconds(hideDuration);
        // 把金币放回箱子里再让它消失
        transform.position = initializePosition;
        Vanish();
    }
    
    public virtual void Vanish()
    {
        // 消失了就拿不到了，就没了，如果没有消失
        if (!m_vanished)
        {
            m_vanished = true;
            m_elapsedLifeTime = 0;
            display.SetActive(false);
            m_collider.enabled = false;
        }
    }
    
    protected virtual void HandleGhosting()
    {
        // 如果是 “幽灵化” 状态
        if (m_ghosting)
        {
            // 让 处于 “幽灵化” 状态的时间 增加
            m_elapsedGhostingTime += Time.deltaTime;
            // 如果 处于 “幽灵化” 状态的时间 大于等于 设定好的ghosting的时间
            if (m_elapsedGhostingTime >= ghostingDuration)
            {
                // 重置 处于 “幽灵化” 状态的时间
                m_elapsedGhostingTime = 0;
                // 停止ghosting
                m_ghosting = false;
            }
        }
    }
    
    protected virtual void HandleLeftTime()
    {
        // 首先这个物体得有生命时间，没有就说明它不会消失
        if (hasLifeTime)
        {
            // 给 流逝的生命时间增加
            m_elapsedLifeTime += Time.deltaTime;
            // 到达临界值
            if (m_elapsedLifeTime >= lifeTimeDuration)
            {
                // 物体消失
                Vanish();
            }
        }
    }

    protected virtual void HandleMovement()
    {
        // 这里主要是重力影响
        m_velocity.y -= gravity * Time.deltaTime;
    }
    
    protected virtual void HandleSweep()
    {
        // 首先获取它运动的方向
        var direction = m_velocity.normalized;
        // 然后获取它运动的速度
        var magnitude = m_velocity.magnitude;
        // 计算它一帧要运动的距离
        var distance = magnitude * Time.deltaTime;
        
        // 发出球形射线，从 transform.position 开始，射线半径为 collisionRadius，射线方向是 direction，获取到碰撞物体 hit，检测距离是 distance，检测场景内哪一层的东西 设置为默认，忽略触发器检测。
        if (Physics.SphereCast(transform.position, collisionRadius, direction, 
                out var hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {  
            // 如果检测到的碰撞体不是玩家 （这里GameTag类没有声明，在下面声明）
            if (!hit.collider.CompareTag(GameTags.Player))
            {
                // 获取碰到这个物体后的反弹方向
                var bounceDirection = Vector3.Reflect(direction, hit.normal);
                // 重新设定速率，因为速率是有方向的，碰到墙上地上等地方要反弹的话就得改变它，bounciness 是衰减的系数
                m_velocity = bounceDirection * magnitude * bounciness;
                // 反弹得有个度，不能说你速度很快一下弹飞了，所以在二者之间取个最小值
                m_velocity.y = Mathf.Min(m_velocity.y, maxBounceYVelocity);
                // 如果垂直速度到了临界值，我们就得让他停下来了，不能弹个没完没了
                if (m_velocity.y <= minForceToStopPhysics)
                {
                    // 关闭这些物理的计算
                    usePhysics = false;
                }
                
                // 不是player吃了金币，那就播放金币撞墙的音效
                m_audio.Stop();
                m_audio.PlayOneShot(collisionClip);
            }
        }
        
        // 最后应用一下它的位置改变
        transform.position += m_velocity * Time.deltaTime;
    }

    
    // 一开始的时候我们要初始化场景里面的这些可收集物，我们都要干什么呢？
    protected void Awake()
    {
        // 首先初始化音效，吃金币会有对应的音效
        InitializeAudio();
        // 接下来初始化碰撞体
        InitializeCollider();
        // 初始化它的位置
        InitializeTransform();
        // 初始化展示
        InitializeDisplay();
        // 初始化速率
        InitializeVelocity();
    }
    
    // 初始化完了，那就得看看怎么使用
    protected virtual void Update()
    {
        // 有的时候金币你长时间不吃就会消失，所以这里判断一下它消失了没有，如果没有消失
        if (!m_vanished)
        {
            // 处理幻影时间
            HandleGhosting();
            // 处理剩余时间
            HandleLeftTime();
            
            // 如果启用物理效果，也就是这个可收集物会移动，不是固定在一个地方的
            if (usePhysics)
            {
                // 处理移动（主要是重力）
                HandleMovement();
                // 处理滑动相关
                HandleSweep();
            }
        }
    }
    
    // 这两个是工具函数
    // 判断当Trigger触发时
    protected virtual void OnTriggerStay(Collider other)
    {
        // 如果收集物在接触的状态了，并且接触这个收集物的collider是player
        if (collectOnContact && other.CompareTag(GameTags.Player))
        {
            // 那么就尝试拿到 player，然后进行金币收集
            if (other.TryGetComponent<Player>(out var player))
            {
                Collect(player);
            }
        }
    }
    
    // 画个线
    protected void OnDrawGizmos()
    {
        if (usePhysics)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, collisionRadius);
        }
    }
}
