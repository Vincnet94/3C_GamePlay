using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewPlayerStats", menuName = "ScriptableObject/New Player Stats")]
public class PlayerStats : EntityStats<PlayerStats>
{
    // 人物移动的速度阈值，转向时的阻力，走路时的加速度等等属性，这些属性影响人物操作的手感，可以自己后期进行调试。
    // 这里暴露给Inspector窗口，以便我们后期调试人物移动的手感。当然还会往这里面加很多东西，比如人物的攻击力，防御值这些类似的属性。
    
    [Header("General Stats")]
    public float pushForce = 4f;            // 推力
    public float rotationDegree = 970f;     // 旋转速度
    public float gravity = 38f;             // 玩家未接地但向上移动时所受的向下作用力
    public float gravityTopSpeed = 50f;     // 玩家下落时的最大速度
    public float fallGravity = 65f;         // 玩家未接地且向下移动时所受的向下作用力
    public float snapForce = 15f;           // 当玩家处于地面时，用于保持接地状态的向下作用力
    public float slideForce = 10f;          // 玩家滑下斜坡时施加的力
    
    
    [Header("Motion Stats")]
    public bool applySlopeFactor = true;    // 若为真，速度会根据斜坡角度调整
    public float acceleration = 13f;        // 步行加速度 
    public float deceleration = 28f;        // 步行减速度
    public float brakeThreshold = -0.8f;    // 刹车阈值，小于 0 意味着两个向量夹角大于 90°
    public float topSpeed = 7.5f;           // 步行最高速度
    public float airAcceleration = 32f;     // 空中加速度
    public float turningDrag = 28f;         // 步行时转向阻力
    public float friction = 16f;            // 地面摩檫力
    public float slopeFriction = 18f;       // 斜坡摩擦力
    public float slopeUpwardForce = 25f;    // 玩家在斜坡上向上移动时施加的力
    public float slopeDownwardForce = 28f;  // 玩家在斜坡上向下移动时施加的力
    
    
    [Header("Running Stats")] 
    public float runningAcceleration = 16f; // 跑步时的加速度
    public float runningTopSpeed = 9f;      // 跑步时的最大速度
    public float runningTurnnignDrag = 14f; // 跑步时转向阻力
    
    
    [Header("Jump Stats")] 
    public int multiJumps = 1;                  // 最多跳跃次数
    public float coyoteJumpThreshold = 0.15f;   // 土狼时间，玩家离开地面后仍可跳跃的时间阈值
    public float maxJumpHeight = 17f;           // 最大弹跳力
    public float minJumpHeight = 10f;           // 最小弹跳力
    
    
    [Header("Stomp Attack Stats")]
    public bool canStompAttack = true;
    public float stompAirTime = 0.8f;           // 踩踏攻击在空中的时间
    public float stompDownwardForce = 20f;      // 玩家进行踩踏攻击时施加的向下的力
    public float stompGroundTime = 0.5f;        // 踩踏攻击接触地面后的持续时间
    public float stompGroundLeapHeight = 10f;   // 踩踏攻击接触地面后反弹的高度
    
    
    [Header("Hurt Stats")] 
    public float hurtBackwardsForce = 5f;       // 受到伤害时，会有一个大小为 5 的力将其向后推动
    public float hurtUpwardsForce = 10f;        // 受到伤害时，会有一个大小为 10 的力将其向上推动
    
    
    [Header("Spin Stats")] 
    public bool canSpin = true;                 // 若为真，玩家可以执行旋转攻击
    public bool canAirSpin = true;              // 若为真，玩家在空中时可以执行旋转攻击
    public int allowedAirSpinCount = 1;         // 玩家在空中可以执行的旋转攻击次数
    public float airSpinUpwardForce = 10f;      // 空中开始旋转时，施加给玩家的向上作用力
    public float spinDuration = 0.5f;           // 旋转攻击的持续时间
    
    
    [Header("Pick Throw Stats")] 
    public bool canPickUp = true;               // 若为真，玩家可以拾取物品
    public bool canPickUpAir = false;           // 若为真，玩家在空中可以拾取物品
    public float throwVelocityMultiplier = 1.5f;    // 投掷物体时施加的力的系数
    public float pickDistance = 0.5f;           // 拾取距离
    
    
    
    [Header("Ledge Hanging Stats")] 
    public bool canLedgeHang = true;
    public LayerMask ledgeHangingLayer;
    public Vector3 ledgeHangingSkinOffset;
    public float ledgeMaxForwardDistance = 0.25f;
    public float ledgeMaxDownwardDistance = 0.25f;
    public float ledgeSideMaxDistance = 0.5f;
    public float ledgeSideHeightOffset = 0.15f; 
    public float ledgeSideCollisionRadius = 0.25f;
    public float ledgeMovementSpeed = 1.5f;

    
    [Header("Ledge Climbing Stats")] 
    public bool canClimbLedge = true;
    public LayerMask ledgeClimbingLayer;
    public Vector3 ledgeClimbingSkinOffset;
    public float ledgeClimbingDuration = 1f;
    
    
    [Header("Rail Grinding Stats")] 
    public bool useCustomCollision = true;          // 若为真，玩家在轨道滑行时将使用自定义碰撞检测
    public float grindRadiusOffset = 0.26f;
    public float minGrindInitialSpeed = 10f;        // 开始轨道滑行时玩家的最小速度
    public float minGrindSpeed = 5f;                // 轨道滑行时玩家能达到的最小速度
    public float grindTopSpeed = 25f;               // 轨道滑行时玩家能达到的最大速度
    
    
    [Header("Rail Grinding Brake")] 
    public bool canGrindBrake = true;
    public float grindBrakeDeceleration = 10f;
    
    
    [Header("Rail Grinding Dash Stats")] 
    public bool canGrindDash = true;
    public bool applyGrindingSlopeFactor = true;
    public float grindDashCoolDown = 0.5f;
    public float grindDashForce = 25f;
    
    
    [Header("Swimming Stats")] 
    public float waterConversion = 0.35f;       // 水中速度转换系数
    public float waterRotationdDegree = 360f;     // 游泳时的旋转角度
    public float waterUpwardForce = 8f;     // 玩家在水下时施加的向上的力
    public float waterJumpHeight = 15f;     // 玩家从水中跳跃时施加的力
    public float waterTurningDrag = 2.5f;   // 水中转向阻力
    public float swimAcceleration = 4f;     // 游泳时的加速度
    public float swimDeceleration = 3f;     // 游泳时的减速度
    public float swimTopSpeed = 4f;         // 游泳时最大速度
    public float swimDiveForce = 15f;       // 潜水时施加的力
    
    
    [Header("Backflip Stats")] 
    public bool canBackflip = true;
    public bool backflipLockMovement = true;
    public float backflipJumpHeight = 23f;
    public float backflipGravity = 35f;
    public float backflipTurningDrag = 2.5f;
    public float backflipAirAcceleration = 12f;
    public float backflipTopSpeed = 7.5f;
    public float backflipBackwardForce = 4f;
    public float backflipBackwardTurnForce = 8f;
    
    
    [Header("Crouch Stats")] 
    public float crouchHeight = 1f;     // 玩家蹲下时的高度
    public float crouchFriction = 10f;  // 蹲下时的摩擦力
    
    
    [Header("Crawling Stats")] 
    public float crawlingAcceleration = 8f;     // 爬行时的加速度
    public float crawlingFriction = 32f;        // 爬行时的摩擦力
    public float crawlingTopSpeed = 2.5f;       // 爬行时最大速度
    public float crawlingTurningDrag = 3f;      // 爬行时的转向阻力
    
    
    [Header("Air Dive Stats")] 
    public bool canAirDive = true;              // 如果为真，玩家可以进行空中俯冲
    public bool applyDiveSlopeFactor = true;    // 
    public float airDiveForwardForce = 16f;
    public float airDiveFriction = 32f;
    public float airDiveSlopeFriction = 12f;
    public float airDiveGroundLeapHeight = 10f;
    public float airDiveRotationSpeed = 45f;
    
    
    [Header("Gliding Stats")] 
    public bool canGlide = true;
    public float glidingGravity = 10f;
    public float glidingMaxFallSpeed = 2f;
    public float glidingTurningDrag = 8f;
    
    
    [Header("Dash Stats")] 
    public bool canAirDash = true;              // 若为真，玩家可以在空中执行冲刺
    public bool canGroundDash = true;           // 若为真，玩家可以在地面上执行冲刺
    public float dashForce = 25f;               // 冲刺时施加给玩家的向前作用力
    public float dashDuration = 0.3f;           // 冲刺的持续时间
    public float groundDashCoolDown = 0.5f;     // 地面冲刺后需要等待的冷却时间
    public int allowedAirDash = 1;              // 玩家在空中可以执行的冲刺次数。
    
    
    [Header("Wall Drag Stats")] 
    public bool canWallDrag = true;     // 如果为 true，玩家接触墙壁时可以在墙壁上拖动
    public bool wallJumpLockMovement = true;    // 如果为 true，玩家在墙壁跳跃后短时间内不能移动
    public LayerMask wallDragLayers;        // 能够进行拖动的墙壁对应的图层
    public Vector3 wallDragSkinOffset;      // 玩家在进行拖动时，皮肤的偏移量
    public float wallDragGravity = 12f;     // 在墙壁拖动时的重力
    public float wallJumpDistance = 8f;     // 玩家从墙壁跳跃时，远离墙壁的力
    public float wallJumpHeight = 15f;      // 玩家从墙壁跳跃时，远离墙壁的力
    
    
    [Header("Pole Climb Stats")] 
    public bool canPoleClimb = true;        // 如果为 true，玩家接触杆子时可以攀爬杆子
    public Vector3 poleClimbSkinOffset;     // 玩家攀爬杆子时，皮肤的偏移量
    public float poleClimbUpSpeed = 3f;     // 玩家向上攀爬杆子时的速度
    public float poleClimbDownSpeed = 8f;       // 玩家向下攀爬杆子时的速度
    public float poleClimbRotationSpeed = 2f;   // 玩家绕杆子旋转时能达到的最大速度
    public float poleJumpDistance = 8f;    // 玩家从杆子跳跃时，远离杆子的力
    public float poleJumpHeight = 15f;     // 玩家从杆子跳跃时，向上的力
}