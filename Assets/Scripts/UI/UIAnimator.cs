using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 要求使用这个脚本必须要有Animator，因为既然是UI的动画，那肯定得有动画组件
[RequireComponent(typeof(Animator))]
public class UIAnimator : MonoBehaviour
{
    public UnityEvent OnShow;           // 展示时发送的事件
    public UnityEvent OnHide;           // 隐藏时要发送的事件
    
    public bool hiddenOnAwake;          // 隐藏时要发送的事件
    
    public string hideTrigger = "Hide";
    public string showTrigger = "Show";
    
    protected Animator m_animator;      // 获取Animator组件

  
    // 激活
    public virtual void SetActive(bool value)
    {
        gameObject.SetActive(value);
    }

    // 展示
    public virtual void Show()
    {
        // 改变Show这个Trigger，改变动画状态
        m_animator.SetTrigger(showTrigger);
        OnShow?.Invoke();
    }

    public virtual void Hide()
    {
        // 改变Hide Trigger，改变动画状态
        m_animator.SetTrigger(hideTrigger);
        OnHide?.Invoke();
    }
    
    protected virtual void Awake()
    {
        // 初始化，获取到自身的动画组件以对他操作
        m_animator = GetComponent<Animator>();
        
        // 如果需要开始时就隐藏它
        if (hiddenOnAwake)
        {
            // 播放隐藏动画
            m_animator.Play(hideTrigger, 0, 1);
        }
    }

}
