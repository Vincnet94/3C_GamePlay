using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEventListener : MonoBehaviour 
{
    public Player player;
    public PlayerEvents events;

    protected virtual void InitializePlayer()
    {
        if (!player)
        {
            player = GetComponentInParent<Player>();
        }
    }

    protected virtual void InitializeCallbacks()
    {
        // 这里看起来像是冗余，套了两层，实际上() => events.OnJump.Invoke()，是执行上层对象检视面板绑定的事件
        // 如：Heavy Stomp Hitbox 中 踩踏事件
        player.playerEvents.OnStompFalling.AddListener(() => events.OnStompFalling.Invoke());
        player.playerEvents.OnStompEnding.AddListener(() => events.OnStompEnding.Invoke());
        
        // 剩下这些没实现
        player.playerEvents.OnJump.AddListener(() => events.OnJump.Invoke());
        player.playerEvents. OnHurt.AddListener(() => events.OnHurt.Invoke());
        player.playerEvents.OnDie.AddListener(() => events.OnDie.Invoke());
        player.playerEvents.OnSpin.AddListener(() => events.OnSpin.Invoke());
        player.playerEvents.OnPickUp.AddListener(() => events.OnPickUp.Invoke());
        player.playerEvents.OnThrow.AddListener(() => events.OnThrow.Invoke());
        player.playerEvents.OnStompStarted.AddListener(() => events.OnStompStarted.Invoke());
        player.playerEvents.OnStompLanding.AddListener(() => events.OnStompLanding.Invoke());
        player.playerEvents.OnLedgeGrabbed.AddListener(() => events.OnLedgeGrabbed.Invoke());
        player.playerEvents.OnLedgeClimbing.AddListener(() => events.OnLedgeClimbing.Invoke());
        player.playerEvents.OnAirDive.AddListener(() => events.OnAirDive.Invoke());
        player.playerEvents.OnBackflip.AddListener(() => events.OnBackflip.Invoke());
        player.playerEvents.OnGlidingStart.AddListener(() => events.OnGlidingStart.Invoke());
        player.playerEvents.OnGlidingStop.AddListener(() => events.OnGlidingStop.Invoke());
        player.playerEvents.OnDashStarted.AddListener(() => events.OnDashStarted.Invoke());
        player.playerEvents.OnDashEnd.AddListener(() => events.OnDashEnd.Invoke());
    }

    protected void Start()
    {
        InitializePlayer();
        InitializeCallbacks();
    }
}
