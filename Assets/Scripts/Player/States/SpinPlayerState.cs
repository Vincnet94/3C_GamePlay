using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        // 如果玩家不在地面上
        if (!entity.isGrounded)
        {
            // 在空中攻击要往上飞一下
            entity.verticalVelocity = Vector3.up * entity.stats.current.airSpinUpwardForce;
        }
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        entity.StompAttack();
        entity.AirDive();
        entity.AccelerateToInputDirection();
        
        // 如果进入状态的时间超过了攻击的时间，就要退出状态
        if (timeSinceEntered >= entity.stats.current.spinDuration)
        {
            // 在地面上时切换为idle，在空中时切换为fall
            if (entity.isGrounded)
            {
                entity.states.Change<IdlePlayerState>();
            }
            else
            {
                entity.states.Change<FallPlayerState>();
            }
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}
