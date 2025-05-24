using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        // 进入冲刺状态时，清零玩家速度
        entity.verticalVelocity = Vector3.zero;
        // 给玩家向前的冲刺速度
        entity.lateralVelocity = entity.transform.forward * entity.stats.current.dashForce;
        entity.playerEvents.OnDashStarted?.Invoke();
    }

    protected override void OnExit(Player entity)
    {
        // 冲刺结束时，要将速度控制在最大速度内
        entity.lateralVelocity = Vector3.ClampMagnitude(entity.lateralVelocity, entity.stats.current.topSpeed);
        entity.playerEvents.OnDashEnd?.Invoke();
    }

    protected override void OnStep(Player entity)
    {
        // 冲刺时检测跳跃
        entity.Jump();
        
        // 如果冲刺的时间已经超过了规定时间
        if (timeSinceEntered > entity.stats.current.dashDuration)
        {
            // 在地面就walk
            if (entity.isGrounded)
            {
                entity.states.Change<WalkPlayerState>();
            }
            else // 不在地面就fall
            {
                entity.states.Change<FallPlayerState>();
            }
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        entity.PushRigidbody(other);
        entity.WallDrag(other);
        entity.GrabPole(other);
    }
}
