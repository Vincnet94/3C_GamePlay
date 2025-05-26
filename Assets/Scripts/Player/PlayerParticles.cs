using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerParticles : MonoBehaviour
{
    public float walkDustMinSpeed = 3.5f;
    public float landingParticleMinSpeed = 5f;
    
    public ParticleSystem walkDust;
    public ParticleSystem landingDust;
    public ParticleSystem hurtDust;
    public ParticleSystem dashDust;
    public ParticleSystem speedTrails;
    public ParticleSystem grindTrails;
    
    protected Player m_player;

    public virtual void Play(ParticleSystem particle)
    {
        if (!particle.isPlaying)
        {
            particle.Play();
        }
    }

    public virtual void Stop(ParticleSystem particle, bool clear = false)
    {
        if (particle.isPlaying)
        {
            // 停止播放有两种模式，清除和不清除
            var mode = clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting;
            particle.Stop(true, mode);
        }
    }
    
    protected virtual void HandleLandParticle()
    {
        // 不在水里且落地速度大于设定的速度
        if (!m_player.onWater && Mathf.Abs(m_player.velocity.y) >= landingParticleMinSpeed)
        {
            Play(landingDust);
        }
    }

    protected virtual void HandleWalkParticle()
    {
        // 在地上且不在水里时
        if (m_player.isGrounded && !m_player.onWater)
        {
            // 走路速度大于设定值
            if (m_player.lateralVelocity.magnitude > walkDustMinSpeed)
            {
                Play(walkDust);
            }
            else
            {
                Stop(walkDust);
            }
        }
        else
        {
            Stop(walkDust);
        }
    }

    protected virtual void HandleHurtParticle()
    {
        Play(hurtDust);
    }
    
    protected virtual void HandleDashParticle()
    {
        Play(dashDust);
        Play(speedTrails);
    }

    protected virtual void HandleRailParticle()
    {
        if (m_player.onRails)
        {
            Play(grindTrails);
        }
        else
        {
            Stop(grindTrails, true);
        }
    }
    
    protected void Start()
    {
        // 特效只播放一次的，就用事件来播放，
        // 特效需要循环播放的，就在Update调用
        
        m_player = GetComponent<Player>();
        m_player.entityEvents.OnGroundEnter.AddListener(HandleLandParticle);
        m_player.playerEvents.OnHurt.AddListener(HandleHurtParticle);
        m_player.playerEvents.OnDashStarted.AddListener(HandleDashParticle);
        m_player.playerEvents.OnDashEnd.AddListener(() => Stop(speedTrails, true));
    }

    protected virtual void Update()
    {
        HandleWalkParticle();
        HandleRailParticle();
    }
}
