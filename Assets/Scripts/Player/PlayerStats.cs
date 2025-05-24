using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerStats", menuName = "ScriptableObject/New Player Stats")]
public class PlayerStats : EntityStats<PlayerStats>
{
    // 人物移动的速度阈值，转向时的阻力，走路时的加速度等等属性，这些属性影响人物操作的手感，可以自己后期进行调试。
    // 这里暴露给Inspector窗口，以便我们后期调试人物移动的手感。当然还会往这里面加很多东西，比如人物的攻击力，防御值这些类似的属性。
    
    [Header("General Stats")]
    public float pushForce = 4f;            // 推力
    public float rotationSpeed = 970f;      // 转动速度要高一点，不然转半天转不过来
    public float gravity = 38f;             // 常规重力
    public float gravityTopSpeed = 50f;     // 最大下落速度
    public float fallGravity = 65f;         // 下落时的重力，比 gravity 大，为了增强下落手感
    public float snapForce = 15f;           // 控制角色被拉向地面的力的大小
    public float slideForce = 10f;
    
    [Header("Motion Stats")] 
    public float brakeThreshold = -0.8f;    // 刹车阈值
    public float deceleration = 28f;        // 刹车时的减速度
    public float friction = 16f;            // 常规地面摩檫力（减速力）
    public float turningDrag = 28f;         // 步行转弯阻力
    public float acceleration = 13f;        // 步行加速度  
    public float topSpeed = 7.5f;           // 步行最高速度，按照我写的数值来做，后面就不用修bug了
    public float airAcceleration = 32f;     // 空中加速度
    public float slopeUpwardForce = 25f;
    public float slopeDownwardForce = 28f;
    public bool applySlopeFactor = true;
    public float slopeFriction = 18f;

    [Header("Running Stats")] 
    public float runningAcceleration = 16f; // 奔跑时的加速度
    public float runningTopSpeed = 9f;      // 奔跑时的最高速度
    public float runningTurnnignDrag = 14f; // 奔跑时转弯阻力
    
    [Header("Jump Stats")] 
    public int multiJumps = 1;                  // 最多跳跃次数
    public float coyoteJumpThreshold = 0.15f;   // 土狼时间，玩家离开地面后仍可跳跃的时间阈值
    public float maxJumpHeight = 17f;           // 跳跃最大高度
    public float minJumpHeight = 10f;           // 跳跃最小高度
    
    [Header("Stomp Attack Stats")] 
    public bool canStompAttack = true;
    public float stompAirTime = 0.8f;           // 踩踏攻击在空中的时间
    public float stompDownwardForce = 20f;      // 踩踏攻击时的向下作用力
    public float stompGroundTime = 0.5f;        // 踩踏攻击接触地面后的持续时间
    public float stompGroundLeapHeight = 10f;   // 踩踏攻击接触地面后反弹的高度
    
    [Header("Hurt Stats")] 
    public float hurtBackwardsForce = 5f;       // 受到伤害时，会有一个大小为 5 的力将其向后推动
    public float hurtUpwardsForce = 10f;        // 受到伤害时，会有一个大小为 10 的力将其向上推动
    
    [Header("Spin Stats")] 
    public bool canSpin = true;
    public bool canAirSpin = true;
    public int allowedAirSpinCount = 1;
    public float airSpinUpwardForce = 10f;
    public float spinDuration = 0.5f;
    
    [Header("Pick Throw Stats")] 
    public bool canPickUp = true; 
    public float throwVelocityMultiplier = 1.5f;
    public float pickDistance = 0.5f;
    public bool canPickUpAir = false;
    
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
    public bool useCustomCollision = true;
    public float grindRadiusOffset = 0.26f;
    public float minGrindInitialSpeed = 10f;
    public float minGrindSpeed = 5f;
    public float grindTopSpeed = 25f;
    
    [Header("Rail Grinding Brake")] 
    public bool canGrindBrake = true;
    public float grindBrakeDeceleration = 10f;
    
    [Header("Rail Grinding Dash Stats")] 
    public bool canGrindDash = true;
    public bool applyGrindingSlopeFactor = true;
    public float grindDashCoolDown = 0.5f;
    public float grindDashForce = 25f;
    
    [Header("Swimming Stats")] 
    public float waterConversion = 0.35f;
    public float waterRotationSpeed = 360f;
    public float waterUpwardForce = 8f;
    public float waterJumpHeight = 15f;
    public float waterTurningDrag = 2.5f;
    public float swimAcceleration = 4f;
    public float swimDeceleration = 3f;
    public float swimTopSpeed = 4f;
    public float swimDiveForce = 15f;
    
    // 这里相较14节的内容有部分修改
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
    public float crouchHeight = 1f;
    public float crouchFriction = 10f;
    
    [Header("Crawling Stats")] 
    public float crawlingAcceleration = 8f;
    public float crawlingFriction = 32f;
    public float crawlingTopSpeed = 2.5f;
    public float crawlingTurningSpeed = 3f;
    
    [Header("Air Dive Stats")] 
    public bool canAirDive = true;
    public bool applyDiveSlopeFactor = true;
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
    public bool canAirDash = true;
    public bool canGroundDash = true;
    public float dashForce = 25f;
    public float dashDuration = 0.3f;
    public float groundDashCoolDown = 0.5f;
    public int allowedAirDashTimes = 1;
    
    [Header("Wall Drag Stats")] 
    public bool canWallDrag = true;
    public bool wallJumpLockMovement = true;
    public LayerMask wallDragLayers;
    public Vector3 wallDragSkinOffset;
    public float wallDragGravity = 12f;
    public float wallJumpDistance = 8f;
    public float wallJumpHeight = 15f;
    
    [Header("Pole Climb Stats")] 
    public bool canPoleClimb = true;
    public Vector3 poleClimbSkinOffset;
    public float poleClimbUpSpeed = 3f;
    public float poleClimbDownSpeed = 8f;
    public float poleClimbRotationSpeed = 2f;
    public float poleClimbJumpDistance = 8f;
    public float poleClimbJumpHeight = 15f;
}