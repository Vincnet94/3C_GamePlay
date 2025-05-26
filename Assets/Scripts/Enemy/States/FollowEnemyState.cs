using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowEnemyState : EnemyState
{
    protected override void OnEnter(Enemy entity)
    {
    }

    protected override void OnExit(Enemy entity)
    {
    }
    
    // 锁定玩家时，进行follow
    protected override void OnStep(Enemy entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        
        // 算出玩家在哪个方向
        var head = entity.player.position - entity.position;
        var direction = new Vector3(head.x, 0, head.z).normalized;
        
        // 朝着玩家方向前进
        entity.Accelerate(direction, entity.stats.current.followAcceleration, entity.stats.current.followTopSpeed);
        entity.FaceDirectionSmooth(direction);
    }

    protected override void OnContact(Enemy entity, Collider other)
    {
    }
}
