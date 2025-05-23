using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        entity.Jump();
        entity.Fall();
        entity.Spin();
        entity.PickAndThrow();
        entity.Dash();
        entity.RegularSlopeFactor();
        
        // 移动的话就要拿到他相机的方向了，要做一些处理
        // 单位向量，为(axis.x, 0, axis.y) ，其中 ∈[-1,1]
        var inputDirection = entity.inputs.GetMovementCameraDirection();
        
        // 同样的，如果是有效输入
        if (inputDirection.sqrMagnitude > 0)
        {
            // 这个点积的意义就是 dot 等于 entity.lateralVelocity 在 inputDirection方向上的投影，即dot 的值代表了 entity.lateralVelocity 在 inputDirection 方向上的分量大小
            // 假设同向，entity.lateralVelocity 可以分解为 沿inputDirection方向上且模长为dot的向量 + 一个转向阻力向量
            // 那么就可以将 dot 看作是 inputDirection 的有效速度值
            var dot = Vector3.Dot(inputDirection, entity.lateralVelocity);
            
            // 判断在输入方向上的速度有没有达到这个移动的阈值，如果没有达到这个阈值，那就不需要移动。
            // 只要 0<θ<143.2°，就能加速向前走，如果brakeThreshold取-1，就需要实际运动方向与输入方向完全相反，太极端，考虑到惯性只要大于-1都行
            if (dot >= entity.stats.current.brakeThreshold)
            {
                // 把方向传进去，给这个方向加一个加速度。没写这个函数，所以要去Player里面实现它了。
                entity.Accelerate(inputDirection);
                
                // 我们现在要开始加入旋转相关的功能了，具体的流程其实和Accelerate函数相似，因为player要转身，怪物也要转身，它们的具体实现可能不同，但是底层的逻辑还是一样的。
                entity.FaceDirectionSmooth(entity.lateralVelocity);
            }
            else
            {
                // 按了反方向的键要刹车
                entity.states.Change<BrakePlayerState>();
            }
        }
        else
        {
            // 当没有方向输入时，我们就要给他加摩擦力，让他停下来
            entity.Friction();
            
            // 侧向速度为0时，切换为idle状态。
            if (entity.lateralVelocity.sqrMagnitude <= 0)
            {
                entity.states.Change<IdlePlayerState>();
            }
        }
        
        if (entity.inputs.GetCrouchAndCrawl())
        {
            entity.states.Change<CrouchPlayerState>();
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        entity.PushRigidbody(other);
    }
}