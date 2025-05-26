using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityHitbox : MonoBehaviour
{
    [Header("Attack Settings")] 
    public int damage = 1;
    public bool breakObjects = true;
    
    [Header("Rebound Settings")] 
    public bool rebound;
    public float reboundMinForce = 10f;
    public float reboundMaxForce = 25f;
    
    [Header("Push Back Settings")] 
    public bool pushBack;
    public float pushBackMinMagnitude = 5f;
    public float pushBackMaxMagnitude = 10f;
    
    protected Entity m_entity;
    protected Collider m_collider;
    
    // 首先初始化Entity
    protected virtual void InitializeEntity()
    {
        if (!m_entity)
        {
            // 注意，要拿到entity，要在它的父对象里面找，它本身挂载的地方肯定不是entity本身，而是entity下的碰撞盒
            m_entity = GetComponentInParent<Entity>();
        }
    }
    
    protected virtual void InitializeCollider()
    {
        // 拿到碰撞盒
        m_collider = GetComponent<Collider>();
        m_collider.isTrigger = true;
    }
    
    protected virtual void HandleEntityAttack(Entity target)
    {
        // 攻击就应用伤害
        target.ApplyDamage(damage, transform.position);
    }
    
    protected virtual void HandleRebound()
    {
        // 如果能反弹
        if (rebound)
        {
            // 算出反弹力
            var force = -m_entity.velocity.y;
            force = Mathf.Clamp(force, reboundMinForce, reboundMaxForce);
            // 给自身施加反弹力
            m_entity.verticalVelocity = Vector3.up * force;
        }
    }
    
    protected virtual void HandlePushBack()
    {
        // 如果能推开
        if (pushBack)
        {
            // 给自身施加推开的力
            var force = -m_entity.lateralVelocity.magnitude;
            force = Mathf.Clamp(force, pushBackMinMagnitude, pushBackMaxMagnitude);
            m_entity.lateralVelocity = -transform.forward * force;
        }
    }
    
    protected virtual void HandleBreakableObject(Breakable breakable)
    {
        // 如果能打破物品
        if (breakObjects)
        {
            // 打破箱子
            breakable.Break();
        }
    }
    
    protected virtual void HandleCollision(Collider other)
    {
        // 如果这个打到的实体不是自身
        if (other != m_entity.controller)
        {
            // 拿到这个实体的对象
            if (other.TryGetComponent(out Entity target))
            {
                // 攻击
                HandleEntityAttack(target);
                HandleRebound();
                HandlePushBack();
            } // 如果拿不到实体对象，那就看看是不是可破坏的箱子
            else if (other.TryGetComponent(out Breakable breakable))
            {
                // 破坏箱子
                HandleBreakableObject(breakable);
            }
        }
    }

    protected virtual void HandleCustomCollision(Collider other)
    {
        // 自定义碰撞暂时空着
    }
    
    
    protected virtual void Start()
    {
        InitializeEntity();
        InitializeCollider();
    }
    
    // 当发生碰撞时，即攻击碰撞盒碰到实体了
    protected void OnTriggerEnter(Collider other)
    {
        // 处理碰撞
        HandleCollision(other);
        HandleCustomCollision(other);
    }
}
