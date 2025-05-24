using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        // 人在下落的时候肯定要受重力影响
        entity.Gravity();
        entity.SnapToGround();
        // 让角色朝向改变到侧向速度的方向
        entity.FaceDirectionSmooth(entity.lateralVelocity);
        entity.AccelerateToInputDirection();
        entity.Jump();
        entity.Spin();
        entity.StompAttack();
        entity.AirDive();
        entity.Glide();
        entity.PickAndThrow();
        entity.LedgeGrab();
        entity.Dash();
        
        // 如果人物在地面上，那就不需要掉落，让他变成idle
        if (entity.isGrounded)
        {
            entity.states.Change<IdlePlayerState>();
        }
        
    }

    protected override void OnContact(Player entity, Collider other)
    {
        entity.PushRigidbody(other);
        entity.WallDrag(other);
        entity.GrabPole(other);
    }
}
