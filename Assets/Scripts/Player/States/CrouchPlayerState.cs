using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrouchPlayerState : PlayerState
{
    // 蹲伏时，人物的碰撞体高度需要降低
    protected override void OnEnter(Player entity)
    {
        entity.ResizeCollider(entity.stats.current.crouchHeight);
    }
    
    // 退出的时候要恢复
    protected override void OnExit(Player entity)
    {
        entity.ResizeCollider(entity.originHeight);
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        entity.Fall();
        // 走路的时候蹲下来了就是减速
        entity.Decelerate(entity.stats.current.crouchFriction);
        
        // 获取输入方向
        var inputDirection = entity.inputs.GetMovementDirection();
        // 如果按了蹲伏键 或者 玩家此时不能站起来
        if (entity.inputs.GetCrouchAndCrawl() || !entity.canStandUp)
        {
            // 当输入方向有效 且 玩家手里没拿东西
            if (inputDirection.sqrMagnitude > 0 && !entity.holding)
            {
                // 如果 玩家此时速度为0
                if (entity.lateralVelocity.sqrMagnitude == 0)
                {
                    // 切换另一个状态，我们还没做，就是蹲着走路
                    entity.states.Change<CrawlingPlayerState>();
                }
            }
            else if (entity.inputs.GetJumpDown()) // 如果蹲下的时候按下了空格
            {
                // 可以后空翻，但跳起来的高度比站着跳低
                entity.Backflip(entity.stats.current.backflipBackwardForce);
            }
        }
        else // 没蹲着就idle
        {
            entity.states.Change<IdlePlayerState>();
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}