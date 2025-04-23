using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerStats", menuName = "ScriptableObject/New Player Stats")]
public class PlayerStats : EntityStats<PlayerStats>
{
    // 人物移动的速度阈值，转向时的阻力，走路时的加速度等等属性，这些属性影响人物操作的手感，可以自己后期进行调试。
    // 这里暴露给Inspector窗口，以便我们后期调试人物移动的手感。当然还会往这里面加很多东西，比如人物的攻击力，防御值这些类似的属性。
    
    [Header("General Stats")]
    public float pushForce = 4f;
    public float rotationSpeed = 970f;      // 转向速度要高一点，不然转半天转不过来
    public float gravity = 38f;             // 常规重力
    public float gravityTopSpeed = 50f;     // 物体在重力作用下能达到的最大速度
    public float fallGravity = 65f;         // 物体下落时的重力，比 gravity 大，为了增强下落手感
    
    [Header("Motion Stats")] 
    public float brakeThreshold = -0.8f;    // 刹车阈值
    public float deceleration = 28f;        // 刹车时受到的阻力，需要比摩擦力大一些
    public float friction = 16f;            // 在平面移动时受到的摩檫力
    public float turningDrag = 28f;         // 步行转弯阻力
    public float acceleration = 13f;        // 步行加速度  
    public float topSpeed = 7.5f;           // 步行最高速度，按照我写的数值来做，后面就不用修bug了
    public float airAcceleration = 32f;     // 空中加速度

    [Header("Running Stats")] 
    public float runningAcceleration = 16f; // 奔跑加速度
    public float runningTopSpeed = 9f;      // 奔跑最高速度
    public float runningTurnnignDrag = 14f; // 奔跑转弯阻力
    
    [Header("Jump Stats")] 
    public int multiJumps = 1;                  //  最多跳跃次数
    public float coyoteJumpThreshold = 0.15f;   //  土狼时间
    public float maxJumpHeight = 17f;           //  跳跃最大高度
    public float minJumpHeight = 10f;           //  跳跃最小高度
    
    // 一会要用到的一些重击状态时的参数
    [Header("Stomp Attack Stats")] 
    public bool canStompAttack = true;
    public float stompAirTime = 0.8f;
    public float stompDownwardForce = 20f;
    public float stompGroundTime = 0.5f;
    public float stompGroundLeapHeight = 10f;
}