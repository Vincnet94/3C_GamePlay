using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
public class PlayerSpinTrail : MonoBehaviour
{
    // 父节点要在手上
    public Transform hand;
    // 我这里加了一个offset，可以让这个轨道位置偏外侧一些，这样旋风的感觉更好
    // 注意更改的是y的值，你可以在unity里面试着改一下看看效果
    public Vector3 offset;
    
    protected TrailRenderer m_trail;
    protected Player m_player;
    
    
    protected virtual void InitializeTrail()
    {
        m_trail = GetComponent<TrailRenderer>();
        m_trail.enabled = false;
    }

    protected virtual void InitializeTransform()
    {
        transform.parent = hand;
        // 在这里加上offset
        transform.localPosition = Vector3.zero + offset;
    }

    protected virtual void InitializePlayer()
    {
        // 要注意这个脚本是要挂到Trail上的，不是Player上的，所以要在父对象里面找Player
        m_player = GetComponentInParent<Player>();
        m_player.states.events.onChange.AddListener(HandleActive);
    }

    protected virtual void HandleActive()
    {
        if (m_player.states.IsCurrentOfType(typeof(SpinPlayerState)))
        {
            m_trail.enabled = true;
        }
        else
        {
            m_trail.enabled = false;
        }
    }
    
    protected void Start()
    {
        InitializeTrail();
        InitializeTransform();
        InitializePlayer();
    }
}
