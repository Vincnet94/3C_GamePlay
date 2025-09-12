using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyStats", menuName = "ScriptableObject/New Enemy Stats")]
public class EnemyStats : EntityStats<EnemyStats>
{
    [Header("General Stats")]
    public float gravity = 35f;         // 重力
    public float snapForce = 15f;       // 敌人在地面时受到的向下吸附力
    public float rotationSpeed = 970f;  // 旋转角度
    public float deceleration = 28f;    // 敌人停止移动时的减速度
    public float friction = 16f;        // 摩擦力
    public float turningDrag = 28f;     // 转向阻力
    
    [Header("View Stats")]
    public float spotRange = 5f;        // 敌人检测玩家的距离
    public float viewRange = 8f;        // 敌人发现玩家后，维持视野追踪的距离
    
    [Header("Contact Attack Stats")]
    public bool canAttackOnContact = true;      // 若为真，敌人接触玩家时会发动攻击
    public bool canContactPushBack = true;      // 若为真，敌人接触玩家时会被击退
    public float contactOffset = 0.15f;         
    public int contactDamage = 1;               // 敌人接触玩家时造成的伤害值
    public float contactPushBackForce = 18f;    // 敌人接触玩家时受到的向后推力
    public float contactSteppingTolerance = 0.1f;   // 若玩家不在敌人正上方，但高度差超过此值，敌人不会造成伤害
    
    [Header("Follow Stats")]
    public float followAcceleration = 10f;      // 敌人追踪玩家时的加速度
    public float followTopSpeed = 2.5f;     // 敌人追踪玩家时的最大速度
    
    [Header("Waypoint Stats")] 
    public bool faceWayPoint = true;        // 若为真，敌人沿路径移动时会朝向当前路点
    public float waypointMinDistance = 0.5f;    // 敌人到达路点的最小判定距离
    public float waypointAcceleration = 10f;    // 敌人沿路径移动时的加速度
    public float waypointTopSpeed = 2f;     // 敌人沿路径移动时的最大速度
}
