using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 刹车状态
public class BrakePlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        var inputDirection = entity.inputs.GetMovementCameraDirection();
        
        // 当目前输入方向与角色面朝向相反时 按下跳跃键
        if (entity.stats.current.canBackflip && 
            Vector3.Dot(inputDirection, entity.transform.forward) < 0 &&
            entity.inputs.GetJumpDown())
        {
            // 后空翻
            entity.Backflip(entity.stats.current.backflipBackwardTurnForce);
        }
        else
        {
            // 否则就是刹车状态的检测
            entity.SnapToGround();
            entity.Jump();
            entity.Fall();
            entity.Decelerate();
        
            if (entity.lateralVelocity.sqrMagnitude == 0)
            {
                entity.states.Change<IdlePlayerState>();
            }
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}
