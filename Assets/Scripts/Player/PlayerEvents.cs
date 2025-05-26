using System;
using UnityEngine.Events;

[Serializable]
public class PlayerEvents
{
    public UnityEvent OnJump;   // 当角色执行跳跃动作时触发该事件。在游戏中，可能会绑定音效播放、动画切换等操作到这个事件上，让玩家在角色跳跃时能听到跳跃音效、看到跳跃动画。
    public UnityEvent OnHurt;   // 当角色受到伤害时触发。在这个事件中，通常会播放受伤音效、显示受伤特效，还可能会触发角色的受伤动画。
    public UnityEvent OnDie;    // 当角色死亡时触发。此事件可用于处理游戏结束逻辑，如显示游戏结束界面、播放死亡音效、销毁角色对象等。
    public UnityEvent OnSpin;   // 当角色执行旋转动作时触发。旋转可能是角色的攻击技能或者躲避动作，该事件可用于处理旋转时的碰撞检测、伤害计算等逻辑。
    public UnityEvent OnPickUp; // 当角色捡起物品时触发。在这个事件中，可以更新角色的物品栏、播放捡起物品的音效、隐藏物品对象等。
    public UnityEvent OnThrow;  // 当角色扔出物品时触发。此事件可用于处理物品的飞行轨迹、碰撞检测等逻辑。
    public UnityEvent OnLedgeGrabbed;   // 当角色抓住边缘时触发。在一些平台游戏中，角色可以抓住墙壁边缘，此事件可用于播放抓住边缘的音效、切换到抓边动画。
    public UnityEvent OnLedgeClimbing;  // 当角色在边缘上进行攀爬动作时触发。可用于处理攀爬动画的播放、攀爬速度的控制等。
    public UnityEvent OnAirDive;    // 当角色在空中进行俯冲动作时触发。例如，在一些平台游戏中，角色可以在空中按下特定按键进行快速俯冲，该事件可用于处理俯冲时的碰撞检测、动画播放等逻辑。
    public UnityEvent OnBackflip;   // 当角色进行后空翻动作时触发。后空翻可能是角色的一个特殊技能或者躲避动作，此事件可用于触发相应的视觉和听觉效果。 
    
    public UnityEvent OnStompStarted;   // 当角色开始踩踏动作时触发。例如，角色从高处落下并准备踩踏地面或敌人时，此事件可用于播放踩踏音效、显示踩踏特效。
    public UnityEvent OnStompFalling;   // 当角色在踩踏过程中处于下落阶段时触发。可用于处理下落过程中的物理模拟、碰撞检测等。
    public UnityEvent OnStompLanding;   // 当角色踩踏落地时触发。这个事件可用于处理落地时的震动效果、伤害计算（如果踩踏到敌人）等。
    public UnityEvent OnStompEnding;    // 当角色踩踏动作结束时触发。可以在这个事件中恢复角色的正常状态、停止踩踏特效等。
  
    public UnityEvent OnGlidingStart;   // 当角色开始滑翔时触发。滑翔是角色的一种特殊移动方式，这个事件可用于播放滑翔音效、显示滑翔特效、切换到滑翔动画。
    public UnityEvent OnGlidingStop;    // 当角色停止滑翔时触发。可以在这个事件中恢复角色的正常移动方式、停止滑翔特效等。
   
    public UnityEvent OnDashStarted;    // 当角色开始冲刺时触发。冲刺是角色的一种快速移动方式，这个事件可用于播放冲刺音效、显示冲刺特效等。
    public UnityEvent OnDashEnd;        // 当角色冲刺结束时触发。可以在这个事件中恢复角色的正常移动速度、停止冲刺特效等。

}