using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrawlingPlayerState : PlayerState
{
    // 爬行和蹲伏是一样的，需要重新设置碰撞体
    protected override void OnEnter(Player entity)
    {
        entity.ResizeCollider(entity.stats.current.crouchHeight);
    }

    protected override void OnExit(Player entity)
    {
        entity.ResizeCollider(entity.originHeight);
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        entity.Jump(); // 我觉得这里有问题，头顶有东西的时候按跳不就坏了
        entity.Fall();
        
        // 注意输入方向不要写错了
        var inputDirection = entity.inputs.GetMovementCameraDirection();

        if (entity.inputs.GetCrouchAndCrawl() || !entity.canStandUp)
        {
            if (inputDirection.sqrMagnitude > 0) // 输入有效
            {
                // 以爬行的参数加速度
                entity.CrawlingAccelerate(inputDirection);
                // 改变面朝向
                entity.FaceDirectionSmooth(entity.lateralVelocity);
            }
            else // 无效就减速
            {
                entity.Decelerate(entity.stats.current.crawlingFriction);
            }
        }
        else // 能站起来了就站起来
        {
            entity.states.Change<IdlePlayerState>();
        }

    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}
