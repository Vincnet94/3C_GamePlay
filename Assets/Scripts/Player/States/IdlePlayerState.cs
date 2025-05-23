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
        entity.SnapToGround();
        entity.Jump();
        entity.Fall();
        entity.Spin();
        entity.PickAndThrow(); 
        entity.RegularSlopeFactor();
        entity.Friction();
        
        // 调用我们上面写好的函数，获取输入的数值 (axis.x, 0, axis.y) ，其中 ∈[-1,1]
        var inputDirection = entity.inputs.GetMovementDirection();
        
        // 我们知道无效输入的时候会返回0向量，那就需要检测一下是否是有效输入
        // 为什么不用inputDirection != Vector3.zero 替代 inputDirection.sqrMagnitude > 0 ，
        // 因为 Vector3.zero 代表它各个方向的速度为0，而速度是浮点值，一般不会对浮点数判断0，所以使用inputDirection.sqrMagnitude，它在精度和性能上都表现更好
        // 之所以还要判断 entity.lateralVelocity.sqrMagnitude， 是因为即使停止，由于惯性，速度不会瞬间为0
        if (inputDirection.sqrMagnitude > 0 || entity.lateralVelocity.sqrMagnitude > 0)
        {
            entity.states.Change<WalkPlayerState>(); // 如果是有效输入，那就改变状态。我们先假设我们要切换到走路的状态。
        }
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}