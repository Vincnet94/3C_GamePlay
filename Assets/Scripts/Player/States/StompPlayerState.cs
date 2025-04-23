using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StompPlayerState : PlayerState
{
    // 玩家在空中的时间
    protected float m_airTimer;
    // 玩家在地面的时间
    protected float m_groundTimer;
    // 玩家是否在掉落
    protected bool m_falling;
    // 玩家是否已经着陆
    protected bool m_landed;
    
    // 这里进入状态的时候就要做一些事了
    protected override void OnEnter(Player entity)
    {
        // 初始化上面声明的变量
        m_landed = m_falling = false;
        m_airTimer = m_groundTimer = 0;
        // 玩家在重击状态时，先把垂直速度设置为0
        entity.velocity = Vector3.zero;
        // 我们很久以前写了一大堆事件，那么现在重击要开始了，发送事件
        entity.playerEvents.OnStompStarted?.Invoke();
    }

    protected override void OnExit(Player entity)
    {
        // 同样，退出重击状态的时候就要发送退出重击的事件
        entity.playerEvents.OnStompEnding?.Invoke();
    }

    protected override void OnStep(Player entity)
    {
        // 玩家没在掉落的时候（重击状态类中的掉落，不是玩家状态的掉落）
        if (!m_falling)
        {
            // 空中时间增加
            m_airTimer += Time.deltaTime;
            // 如果空中时间大于设定好的这个重击空中时间
            if (m_airTimer >= entity.stats.current.stompAirTime)
            {
                // 更改掉落状态（重击状态类中的，不是玩家的掉落状态）
                m_falling = true;
                // 发送重击之正在掉落的事件
                entity.playerEvents.OnStompFalling?.Invoke();
            }
        }
        else // 否则就是在掉落
        {
            // 更改玩家的垂直速度，加上 向下的重击力
            entity.verticalVelocity += Vector3.down * entity.stats.current.stompDownwardForce;
        }
        
        // 如果玩家落地了（玩家状态是落地状态了）
        if (entity.isGrounded)
        {
            // 重击类里如果还没有落地
            if (!m_landed)
            {
                // 那就改成落地，因为玩家已经落地了，在本类里面就要跟玩家状态一样
                m_landed = true;
                entity.playerEvents.OnStompLanding?.Invoke();
            }
            
            // 如果在地面上的时间 大于 这个设定好的重击落地时间
            if (m_groundTimer >= entity.stats.current.stompGroundTime)
            {
                // 给玩家加上一个向上的垂直速度（跳跃高度）
                entity.verticalVelocity = Vector3.up * entity.stats.current.stompGroundLeapHeight;
                // 切换玩家为掉落状态
                entity.states.Change<FallPlayerState>();
            }
            else // 否则就加时间
            {
                m_groundTimer += Time.deltaTime;
            }
        }
        // 重击就是跳起来砸地，在空中时要给一个向下的力来砸地，在地面上时要跳起来，然后这时就是在空中了。
    }

    protected override void OnContact(Player entity, Collider other)
    {
    }
}
