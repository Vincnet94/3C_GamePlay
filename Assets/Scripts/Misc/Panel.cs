using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Panel : MonoBehaviour, IEntityContact
{
    public bool autoToggle;
    public bool requirePlayer;
    public bool requireStomp;
    
    public AudioClip activateClip;
    public AudioClip deActivateClip;

    public UnityEvent OnActivate;
    public UnityEvent OnDeActivate;
    
    protected Collider m_collider;
    protected Collider m_entityActivator;
    protected Collider m_otherActivator;
    protected AudioSource m_audio;
    
    public bool activated { get; protected set; }

    public virtual void Activate()
    {
        // 如果没激活
        if (!activated)
        {
            // 激活音效存在时就播放激活音效
            if (activateClip)
            {
                m_audio.PlayOneShot(activateClip);
            }
            // 激活并发送事件
            activated = true;
            OnActivate?.Invoke();
        }
    }
    
    public virtual void DeActivate()
    {
        if (activated)
        {
            if (deActivateClip)
            {
                m_audio.PlayOneShot(deActivateClip);
            }

            activated = false;
            OnDeActivate?.Invoke();
        }
    }
    
    // 当实体与本物体发生接触的时候，这是实现接口的函数
    public void OnEntityContact(Entity entity)
    {
        // 如果这个实体的垂直速度小于 0 并且 踩到本物体上面了
        if (entity.velocity.y <= 0 && entity.IsPointUnderStep(m_collider.bounds.max))
        {
            // 如果 （不要求Player触发 或者 实体是玩家时）且（不要求重击此物体 或 玩家实体当前状态是 重击状态）
            // 简单来说就是可以被满足条件的实体触发
            if ((!requirePlayer || entity is Player) && 
                (!requireStomp || (entity as Player).states.IsCurrentOfType(typeof(StompPlayerState))))
            {
                // 那么拿到实体的collider
                // controller是角色控制器，继承Collider类，所以能用父类容器装
                m_entityActivator = entity.controller;
            }
        }
    }
    
    protected virtual void Start()
    {
        // 首先，这个挂载了此脚本的物体标签得是Panel
        gameObject.tag = GameTags.Panel;
        // 然后初始化获取它身上的碰撞体和音效
        m_collider = GetComponent<Collider>();
        m_audio = GetComponent<AudioSource>();
    }

    protected virtual void Update()
    {
        // 我们要看看到底是谁想激活它，那这两个东西是哪里来的呢？要看最下面的两个函数
        // 那么拿到这两个collider之后，它们中有一个存在就说明可以被触发，进入判断
        if (m_entityActivator || m_otherActivator)
        {
            // 算一下本物体的中心点
            var center = m_collider.bounds.center;
            // 算一下接触的偏移量（误差量）
            var contactOffset = Physics.defaultContactOffset + 0.1f;
            // 给 包围盒 的尺寸的y值加上误差量
            var size = m_collider.bounds.size + Vector3.up * contactOffset;
            // 新的包围盒就是我们算出来的数值
            var bounds = new Bounds(center, size);
            
            // 这里是bool类型的变量。Collider有bool运算符用来判断该对象是否存在。bounds.Intersects是在判断参数包围盒是否与该包围盒发生交叠
            // 那么从这里可以看出 如果是玩家发生交叠了，那就是true
            var intersectsEntity = m_entityActivator && bounds.Intersects(m_entityActivator.bounds);
            // 同理，如果是其他物体发生交叠了，就是true
            var intersectsOther = m_otherActivator && bounds.Intersects(m_otherActivator.bounds);
            // 只要有东西能触发
            if (intersectsEntity || intersectsOther)
            {
                // 激活触发
                Activate();
            }
            else
            {
                // 否则就置空，因为能进到这里的时候这两个变量肯定都是false
                m_entityActivator = intersectsEntity ? m_entityActivator : null;
                m_otherActivator = intersectsOther ? m_otherActivator : null;
                // 如果允许自动关闭
                if (autoToggle)
                {
                    // 就不激活了
                    DeActivate();
                }
            }
        }
    }
    
    // 当有物体和本物体持续接触时，Collision类包含了接触点、冲击速度等信息。
    protected void OnCollisionStay(Collision other)
    {
        // 如果 既不要求玩家触发也不要求重击触发 且 接触物体的Tag不是玩家
        if (!(requirePlayer || requireStomp) && !other.collider.CompareTag(GameTags.Player))
        {
            // 那也就是其他的物体也能触发，拿到其他物体的collider
            m_otherActivator = other.collider;
        }
    }
}