using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
        entity.Fall();
        entity.Jump();
        entity.Decelerate();
        
        // 当侧向速度为0的时候，我们要切换到idle的状态，毕竟你都停下来了，总不能一直是刹车的动作吧
        if (entity.lateralVelocity.sqrMagnitude == 0)
        {
            entity.states.Change<IdlePlayerState>();
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        
    }
}
