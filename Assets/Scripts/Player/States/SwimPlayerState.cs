using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwimPlayerState : PlayerState
{
    // 进入状态时，要将速度改成水里的速度
    protected override void OnEnter(Player entity)
    {
        entity.velocity *= entity.stats.current.waterConversion;
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        // 如果在水里
        if (entity.onWater)
        {
            // 获取到相机方向，要让玩家按照在水中的系数进行移动和旋转
            var inputDirection = entity.inputs.GetMovementCameraDirection();
            entity.WaterAcceleration(inputDirection);
            entity.WaterFaceDirection(entity.lateralVelocity);
            
            // 如果 玩家在水面下面
            if (entity.position.y < entity.water.bounds.max.y)
            {
                // 触底了就再不能往下降了
                if (entity.isGrounded)
                {
                    entity.verticalVelocity = Vector3.zero;
                }
                // 浮力，让他每帧往上浮
                entity.verticalVelocity += Vector3.up * entity.stats.current.waterUpwardForce * Time.deltaTime;
            }
            else // 在水面上
            {
                // 那也不能再往上了
                entity.verticalVelocity = Vector3.zero;
                // 检测到跳跃按下，那就按照水中跳跃的系数让他跳起来，但是脱离水面以后一定时fall的状态
                if (entity.inputs.GetJumpDown())
                {
                    entity.Jump(entity.stats.current.waterJumpHeight);
                    entity.states.Change<FallPlayerState>();
                }
            }
            
            // 如果在水里面但没有触底 且 按下了潜水键
            if (!entity.isGrounded && entity.inputs.GetDive())
            {
                // 那就给他施加向下的力，潜水下去
                entity.verticalVelocity += Vector3.down * entity.stats.current.swimDiveForce * Time.deltaTime;
            }
            
            // 没有移动输入了，就减速
            if (inputDirection.sqrMagnitude == 0)
            {
                entity.Decelerate(entity.stats.current.swimDeceleration);
            }
        }
        else // 不在水里就退出状态
        {
            entity.states.Change<WalkPlayerState>();
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        // 这是我们在写走路状态的时候就做好的函数，在水里的时候如果顶到一些可以移动的物体，要能推动它们
        entity.PushRigidbody(other);
    }
}
