using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirDivePlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        // 空中滑行状态进入时，先把玩家速度清空
        entity.velocity = Vector3.zero;
        // 给玩家设置新的速度
        entity.lateralVelocity = entity.transform.forward * entity.stats.current.airDiveForwardForce;
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        // 要检测重力和跳跃，但是一般来说都是先跳起来再滑行，这里跳跃也跳不起来，除非掉下来的时候滑行，才能在空中进行跳跃
        entity.Gravity();
        entity.Jump();
        // 如果允许斜坡滑行
        if (entity.stats.current.applyDiveSlopeFactor)
        {
            // 计算斜坡滑行
            entity.SlopeFactor(entity.stats.current.slopeUpwardForce, entity.stats.current.slopeDownwardForce);
        }
        // 设置玩家朝向为行进的方向
        entity.FaceDirection(entity.lateralVelocity);
        
        // 如果落地了
        if (entity.isGrounded)
        {
            // 获取输入方向
            var inputDirection = entity.inputs.GetMovementCameraDirection();
            // 输入方向在玩家坐标系下的本地坐标
            var localInputDirection = entity.transform.InverseTransformDirection(inputDirection);
            // 旋转值
            var rotation = localInputDirection.x * entity.stats.current.airDiveRotationSpeed * Time.deltaTime;
            // 加速方向绕y轴旋转
            entity.lateralVelocity = Quaternion.Euler(0, rotation, 0) * entity.lateralVelocity;

            // 总的就是要把方向旋转到输入方向去

            // 如果在坡上
            if (entity.OnSlopingGround())
            {
                // 以斜坡摩擦力减速
                entity.Decelerate(entity.stats.current.airDiveSlopeFriction);
            }
            else // 否则
            {
                // 以空中摩擦力减速
                entity.Decelerate(entity.stats.current.airDiveFriction);
                // 当速度衰减为0时
                if (entity.lateralVelocity.sqrMagnitude == 0)
                {
                    // 让玩家获得一个垂直速度，并进行掉落
                    entity.verticalVelocity = Vector3.up * entity.stats.current.airDiveGroundLeapHeight;
                    entity.states.Change<FallPlayerState>();
                }
            }
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        if (!entity.isGrounded)
        {
            entity.WallDrag(other);
            entity.GrabPole(other);
        }
    }
}

