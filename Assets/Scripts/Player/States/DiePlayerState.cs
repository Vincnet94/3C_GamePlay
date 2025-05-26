using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiePlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
    }

    protected override void OnExit(Player entity)
    {
    }

    protected override void OnStep(Player entity)
    {
        // 重力检测
        entity.Gravity();
        // 摩擦力检测（死了也会运动直到躺在地上，不能躺在地上还不停的滑行）
        entity.Friction();
        // 确保角色死后贴合地面
        entity.SnapToGround();
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}
