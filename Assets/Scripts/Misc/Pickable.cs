using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 我在给出的原工程里面试了一下，拿起箱子的时候箱子本身要变成trigger

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Pickable : MonoBehaviour, IEntityContact
{
    [Header("General Settings")] 
    public Vector3 offset;
    public float releaseOffset = 0.5f;
    
    [Header("Attack Settings")] 
    public bool attackEnemies = true;
    public int damage = 1;
    public float minDamageSpeed = 5f;
    
    [Header("Respawn Settings")] 
    public bool autoRespawn;
    public bool respawnOnHitHazard;
    public float respawnHeightLimit = -100f;
   
    public bool beingHold { get; protected set; }    // 是不是正在被拿起
    
    protected Collider m_collider;
    protected Rigidbody m_rigidbody;
    protected Vector3 m_initialPosition;     // 记录其原始信息，如果被拿起了父节点就要改成拿起它的实体，被丢了就要改回去
    protected Quaternion m_initialRotation;
    protected Transform m_initialParent;
    protected RigidbodyInterpolation m_interpolation;

    public UnityEvent OnPicked;
    public UnityEvent OnRespawn; // 这个事件应该在Respawn函数里面invoke一下，不过目前课里面没写，我也就不写了，因为之后做会重生的箱子的时候肯定还会用到
    public UnityEvent OnReleased;

    protected void Start()
    {
        m_collider = GetComponent<Collider>();
        m_rigidbody = GetComponent<Rigidbody>();

        m_initialPosition = transform.localPosition;
        m_initialRotation = transform.localRotation;
        m_initialParent = transform.parent;
    }
    
    // 在与实体接触时
    public void OnEntityContact(Entity entity)
    {
        // 这里实现的就是用箱子砸怪物，如果：能用这个东西砸怪物 且 接触的实体是怪物 且 箱子的速度足够快以伤害怪物
        if (attackEnemies && entity is Enemy && m_rigidbody.velocity.magnitude > minDamageSpeed)
        {
            // 那就伤害
            entity.ApplyDamage(damage, transform.position);
        }
    }

    public virtual void Respawn()
    {
        // 所谓重生就是把箱子挪到原来的地方
        m_rigidbody.velocity = Vector3.zero;
        transform.parent = m_initialParent;
        transform.SetPositionAndRotation(m_initialPosition, m_initialRotation);
        // 既然都重生了，箱子的刚体就恢复，也不是trigger了，也没被拿起
        m_rigidbody.isKinematic = m_collider.isTrigger = beingHold = false;
    }
    
    // 这是干啥的？就是说有的箱子它碰到地刺啥的要消失，然后重新生成到原来的位置，你要是玩过传送门就有这个想法了，不小心把箱子弄掉坑里了会重新给你一个箱子
    protected virtual void EvaluateHazardRespawn(Collider other)
    {
        // 箱子能自动重生 且 箱子碰到陷阱会重生 且 碰到的东西是陷阱
        if (autoRespawn && respawnOnHitHazard && other.CompareTag(GameTags.Hazard))
        {
            Respawn();
        }
    }
    
    public virtual void Pick(Transform slot)
    {
        // 没被抓着的时候才能被抓
        if (!beingHold)
        {
            beingHold = true;
            // 绑定父节点到手上
            transform.parent = slot;
            // 移动位置和重置旋转，不要与拿起它的实体穿模了
            transform.localPosition = Vector3.zero + offset;
            transform.localRotation = Quaternion.identity;
            // 关掉一切的实体碰撞，拿起的箱子变虚
            m_rigidbody.isKinematic = true;
            m_collider.isTrigger = true;
            // 刚体插值，用以平滑物理运动的显示效果，默认是关闭的（None）。物理运动以离散的时间步运行，而显卡以可变的帧率渲染，这可能导致物体抖动。对于主角或相机跟随的物体，建议使用插值。
            // 也就是说这个箱子跟着玩家运动的时候关闭插值，因为没有需要物理判断了，不过在此之前要记录下它原来的插值属性，丢掉箱子的时候要重新设置
            m_interpolation = m_rigidbody.interpolation;
            m_rigidbody.interpolation = RigidbodyInterpolation.None;
            OnPicked?.Invoke();
        }
    }

    public virtual void Release(Vector3 direction, float force)
    {
        // 拿着才能丢掉
        if (beingHold)
        {
            // 父节点置空
            transform.parent = null;
            // 丢掉物体时要避免和玩家碰撞，往丢掉的方向挪动一些距离
            transform.position += direction * releaseOffset;
            // 开启物理判断
            m_collider.isTrigger = m_rigidbody.isKinematic = beingHold = false;
            // 恢复插值
            m_rigidbody.interpolation = m_interpolation;
            // 加速
            m_rigidbody.velocity = direction * force;
            OnReleased?.Invoke();
        }
    } 
    
    // 下面这两个函数，都是在碰撞时候触发的。
    
    // 由于我们想做的这个箱子挂了刚体，这两种检测碰撞的函数都是有可能被触发的。
    // 如果箱子和勾了Trigger的碰撞体碰撞了
    protected void OnTriggerEnter(Collider other)
    {
        EvaluateHazardRespawn(other);
    }
    
    // 如果箱子和没有勾Trigger的碰撞体碰撞了 或者 箱子本身勾了Trigger和任何检测碰撞的物体碰撞了
    public void OnCollisionEnter(Collision other)
    {
        EvaluateHazardRespawn(other.collider);
    }
}
