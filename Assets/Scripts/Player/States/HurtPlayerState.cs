using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurtPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        // 受击时也要有重力
        entity.Gravity();
        
        // 如果玩家在地面上 且 垂直速度小等于0
        if (entity.isGrounded && (entity.verticalVelocity.y <= 0))
        {
            // 如果 血量还没空
            if (entity.health.current > 0)
            {
                // 那就变换为 idle
                entity.states.Change<IdlePlayerState>();
            }
            else
            {
                // 没血了就变到死亡状态
                entity.states.Change<DiePlayerState>();
            }
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}
