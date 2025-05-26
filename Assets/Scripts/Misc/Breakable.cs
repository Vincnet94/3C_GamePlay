using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 要想能被打烂，一定会有碰撞体，一定要有被打烂的音效
[RequireComponent(typeof(Collider), typeof(AudioSource))]
public class Breakable : MonoBehaviour
{
    // display就是箱子本身的这个模型
    public GameObject display;
    public AudioClip breakClip;
    
    public UnityEvent OnBreak;
    
    protected Collider m_collider;
    protected AudioSource m_audioSource;
    protected Rigidbody m_rigidbody;
    
    public bool broken { get; protected set; }
    
    public virtual void Break()
    {
        // 没打烂的时候才能打烂
        if (!broken)
        {
            // 有刚体的时候开启 isKinematic， 物体不受物理引擎控制，只能通过脚本直接修改其Transform来移动
            if (m_rigidbody)
            {
                m_rigidbody.isKinematic = true;
            }
            // 被打烂了就要设置相关的状态，让箱子模型消失掉等等
            broken = true;
            display.SetActive(false);
            m_collider.enabled = false;
            m_audioSource.PlayOneShot(breakClip);
            
            OnBreak?.Invoke();
        }
    }
    
    protected void Start()
    {
        m_collider = GetComponent<Collider>();
        m_audioSource = GetComponent<AudioSource>();
        
        // 有的能被打烂的东西没有刚体，所以这里尝试获取，有就拿没有就拉倒
        TryGetComponent(out m_rigidbody);
    }
}
