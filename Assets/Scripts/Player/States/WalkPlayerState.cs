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
        entity.Jump();
        entity.Fall();
        
        // 移动的话就要拿到他相机的方向了，要做一些处理
        var inputDirection = entity.inputs.GetMovementCameraDirection();
        // 同样的，如果是有效输入
        if (inputDirection.sqrMagnitude > 0)
        {
            // 这个点积的意义就是侧向速度在输入方向上的投影长度，可以理解为在目前输入方向上的速度值，即在inputDirection方向上的速度到底是多少。
            var dot = Vector3.Dot(inputDirection, entity.lateralVelocity);
            
            // 判断在输入方向上的速度有没有达到这个移动的阈值，如果没有达到这个阈值，那就不需要移动。
            //（其实你看英文函数命名也能知道，Accelerate是加速度，也就是说我们没有在inputDirection方向上达到移动阈值的速度，那就不给他这个方向上的加速度）
            if (dot >= entity.stats.current.brakeThreshold)
            {
                // 把方向传进去，给这个方向加一个加速度。没写这个函数，所以要去Player里面实现它了。
                entity.Accelerate(inputDirection);
                
                // 我们现在要开始加入旋转相关的功能了，具体的流程其实和Accelerate函数相似，因为player要转身，怪物也要转身，它们的具体实现可能不同，但是底层的逻辑还是一样的。
                entity.FaceDirectionSmooth(entity.lateralVelocity);
            }
            else
            {
                // 到这你应该轻车熟路了，知道该去哪里创建这个状态了。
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
    }

    protected override void OnContact(Player entity, Collider other)
    {
        entity.PushRigidbody(other);
    }
}