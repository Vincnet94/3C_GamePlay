using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdlePlayerState : PlayerState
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
        entity.Friction();
        
        // 调用我们上面写好的函数，获取输入的数值
        var inputDirection = entity.inputs.GetMovementDirection();
        // 我们知道无效输入的时候会返回0向量，那就需要检测一下是否是有效输入
        // 为什么不用inputDirection != Vector3.zero 替代 inputDirection.sqrMagnitude > 0 ，因为它在精度和性能上都表现更好
        if (inputDirection.sqrMagnitude > 0 || entity.lateralVelocity.sqrMagnitude > 0)
        {
            entity.states.Change<WalkPlayerState>(); // 如果是有效输入，那就改变状态。我们先假设我们要切换到走路的状态。
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
        
    }
}