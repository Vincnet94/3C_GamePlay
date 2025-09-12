using System;
using UnityEngine.Events;

[Serializable]
public class PlayerEvents
{
    public UnityEvent OnJump;          // 跳跃事件    
    public UnityEvent OnHurt;          // 受伤事件    
    public UnityEvent OnDie;           // 死亡事件    
    public UnityEvent OnSpin;          // 旋转事件    
    public UnityEvent OnPickUp;        // 拾取物品事件    
    public UnityEvent OnThrow;         // 投掷物品事件    
    public UnityEvent OnLedgeGrabbed;  // 抓住边缘事件    
    public UnityEvent OnLedgeClimbing; // 攀爬边缘事件    
    public UnityEvent OnAirDive;       // 空中俯冲事件    
    public UnityEvent OnBackflip;      // 后空翻事件    
    
    public UnityEvent OnStompStart;  // 踩踏开始事件    
    public UnityEvent OnStompFalling;  // 踩踏下落事件    
    public UnityEvent OnStompLanding;  // 踩踏落地事件    
    public UnityEvent OnStompEnding;   // 踩踏结束事件    
    
    public UnityEvent OnGlidingStart;   // 开始滑翔事件    
    public UnityEvent OnGlidingStop;    // 停止滑翔事件    
    
    public UnityEvent OnDashStart;   // 开始冲刺事件    
    public UnityEvent OnDashEnd;     // 结束冲刺事件
}