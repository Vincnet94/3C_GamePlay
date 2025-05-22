using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Volume : MonoBehaviour
{
    public UnityEvent OnEnter;
    public UnityEvent OnExit;

    public AudioClip enterClip;
    public AudioClip exitClip;
    
    protected Collider m_collider;
    protected AudioSource m_audio;
    
    protected virtual void InitializeCollider()
    {
        m_collider = GetComponent<Collider>();
        // 液体当然要是trigger
        m_collider.isTrigger = true;
    }

    protected virtual void InitializeAudioSource()
    {
        if (!TryGetComponent(out m_audio))
        {
            m_audio = gameObject.AddComponent<AudioSource>();
        }

        m_audio.spatialBlend = 0.5f;
    }
    
    protected void Start()
    {
        // 初始化碰撞体和audioSource
        InitializeCollider();
        InitializeAudioSource();
    }

    protected void OnTriggerEnter(Collider other)
    {
        // 进入液体时，满足 头顶不在液体中 或者 脚底不在液体中
        if (!m_collider.bounds.Contains(other.bounds.max) || !m_collider.bounds.Contains(other.bounds.min))
        {
            // 播放进入音效
            m_audio.PlayOneShot(enterClip);
            OnEnter?.Invoke();
        }
    }

    protected void OnTriggerExit(Collider other)
    {
        // 退出时只需要 完全不包含实体的位置
        if (!m_collider.bounds.Contains(other.transform.position))
        {
            m_audio.PlayOneShot(exitClip);
            OnExit?.Invoke();
        }
    }
}
