using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackflipPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        // 当然后空翻也算是一种特殊的跳，后空翻之后不能连跳，所以把跳跃次数设置为1
        entity.SetJumps(1);
        entity.playerEvents.OnJump?.Invoke();
        
        // 进入后空翻状态了，就锁定位移操作
        if (entity.stats.current.backflipLockMovement)
        {
            entity.inputs.LockMovementDirection();
        }
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        // 如果做了14节，这里就是小修小改，后空翻时受重力影响，同时要进行后空翻自己的位移
        entity.Gravity(entity.stats.current.backflipGravity);
        entity.BackflipAcceleration();
        
        // 如果落地了，那就站好
        if (entity.isGrounded)
        {
            entity.lateralVelocity = Vector3.zero;
            entity.states.Change<IdlePlayerState>();
        } // 如果没落地，还在下落，那就可以触发连招
        else if (entity.verticalVelocity.y < 0)
        {
            entity.Spin();
            entity.AirDive();
            entity.StompAttack();
            entity.Glide();
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        // 后空翻碰到东西的话看看能不能给推开
        entity.PushRigidbody(other);
        entity.WallDrag(other);
        entity.GrabPole(other);
    }
}
