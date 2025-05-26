using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 既然是危险的刺，它要想有作用一定得有碰撞体
[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour, IEntityContact
{
    public bool isSolid;                // 以后我们还可能会做液体的危险物，这里就是选择液体还是固体
    public bool damageOnlyFromAbove;    // 是否只在它上方时才造成伤害
    public int damage = 1;              // 伤害值是多少

    protected Collider m_collider;
    
    protected virtual void TryToApplyDamageTo(Player player)
    {
        // 因为伤害是有一定条件才能触发的，所以是尝试伤害
        // 如果 不是一定要在它上面才能伤害 或者 玩家的垂直速度小于0 且 玩家在这个危险物的上方
        if (!damageOnlyFromAbove || player.velocity.y <= 0 && player.IsPointUnderStep(m_collider.bounds.max))
        {
            // 这时候就满足伤害的条件了，应用伤害效果
            player.ApplyDamage(damage, transform.position);
        }
    }
    
    // 这里是实现继承接口的函数，在实体与它接触时
    public virtual void OnEntityContact(Entity entity)
    {
        // 如果实体是玩家，那就尝试伤害玩家
        if (entity is Player player)
        {
            TryToApplyDamageTo(player);
        }
    }
    
    protected void Awake()
    {
        // 将tag改为Hazard
        tag = GameTags.Hazard;
        // 获取到这个危险物的碰撞体
        m_collider = GetComponent<Collider>();
        // 如果是液体，那就要设置成trigger，不要有碰撞的物理效果
        m_collider.isTrigger = !isSolid;
    }
    
    // 这个函数是为了实现：如果你一直站在危险物上面，也要给出伤害
    protected void OnTriggerStay(Collider other)
    {
        // 如果这个碰撞的实体是玩家
        if (other.CompareTag(GameTags.Player))
        {
            // 能获取到玩家的这个脚本，那就尝试伤害
            if (other.TryGetComponent<Player>(out var player))
            {
                TryToApplyDamageTo(player);
            }
        }
    }
}
