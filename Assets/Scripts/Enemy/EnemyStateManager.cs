using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 和玩家状态机一样，也是通过一个string列表在Inspector窗口里面设置怪物的状态
[RequireComponent(typeof(Enemy))]
public class EnemyStateManager : EntityStateManager<Enemy>
{
    [ClassTypeName(typeof(EnemyState))] 
    public string[] states;

    protected override List<EntityState<Enemy>> GetStateList()
    {
        // 通过反射去创建实例
        return EnemyState.CreateListFromStringArray(states);
    }
}
