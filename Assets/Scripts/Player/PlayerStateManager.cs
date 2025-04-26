using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerStateManager : EntityStateManager<Player>
{
    [ClassTypeName(typeof(PlayerState))] // 打标签，通过面板输入字符串，将来利用反射实例化 PlayerState 的每个子类
    public string[] states; // 我们要有一个状态列表，用字符串数组来保存人物状态。

    protected override List<EntityState<Player>> GetStateList() // 所以我们要通过状态名称来获取真正的状态对象。
    {
        return PlayerState.CreateListFromStringArray(states);
    }
}