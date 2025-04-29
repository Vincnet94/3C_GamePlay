using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 我在给出的原工程里面试了一下，拿起箱子的时候箱子本身要变成trigger

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Pickable : MonoBehaviour, IEntityContact
{
    [Header("Attack Settings")] 
    public bool attackEnemies = true;
    public int damage = 1;
    public float minDamageSpeed = 5f;
    
    [Header("Respawn Settings")] 
    public bool autoRespawn;
    public bool respawnOnHitHazard;
    public float respawnHeightLimit = -100f;
    // 是不是正在被拿起
    public bool beingHold { get; protected set; }
    
    protected Collider m_collider;
    protected Rigidbody m_rigidbody;
    // 记录其原始信息，如果被拿起了父节点就要改成拿起它的实体，被丢了就要改回去
    protected Vector3 m_initialPosition;
    protected Quaternion m_initialRotation;
    protected Transform m_initialParent;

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
