using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlidingPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        // 进入滑翔伞状态时，把玩家的垂直速度设为0
        entity.verticalVelocity = Vector3.zero;
        entity.playerEvents.OnGlidingStart?.Invoke();
    }

    protected override void OnExit(Player entity)
    {
        entity.playerEvents.OnGlidingStop?.Invoke();
    }

    protected override void OnStep(Player entity)
    {
        var inputDirection = entity.inputs.GetMovementCameraDirection();
        
        // 滑翔伞状态下，要对重力进行特殊处理，我们要降落的慢一点
        HandleGlidingGravity(entity);
        // 朝向移动方向
        entity.FaceDirection(entity.lateralVelocity);
        // 以滑翔伞的参数移动
        entity.Accelerate(inputDirection, entity.stats.current.glidingTurningDrag, entity.stats.current.airAcceleration, entity.stats.current.topSpeed);
        // 有可能在空中抓到物体边缘，检测一下
        entity.LedgeGrab();
        
        // 落地了就切换到idle
        if (entity.isGrounded)
        {
            entity.states.Change<IdlePlayerState>();
        }
        else if (!entity.inputs.GetGlide()) // 不打开滑翔伞了就fall
        {
            entity.states.Change<FallPlayerState>();
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        entity.WallDrag(other);
        entity.GrabPole(other);
    }

    protected virtual void HandleGlidingGravity(Player player)
    {
        // 单独计算一下 垂直速度
        var yVelocity = player.verticalVelocity.y;
        // 用glide的重力进行计算
        yVelocity -= player.stats.current.glidingGravity * Time.deltaTime;
        // 当然最大不能超过规定值
        yVelocity = Mathf.Max(yVelocity, -player.stats.current.glidingMaxFallSpeed);
        // 赋值
        player.verticalVelocity = new Vector3(0, yVelocity, 0);
    }
}
