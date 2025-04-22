using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    // 初始默认血量是多少
    public int initial = 3;
    // 最高血量是多少
    public int maxHealth = 3;
    // 血量改变时发送的事件
    public UnityEvent OnChange;
    // 当前血量是多少
    protected int m_currentHealth;
    
    public int current
    {
        get { return m_currentHealth; }
        set
        {
            // 设置当前血量时要看看跟当前的值一样不一样，一样就不设置了
            var last = m_currentHealth;
            if (value != last)
            {
                // 别让血量超出规定范围
                m_currentHealth = Mathf.Clamp(value, 0, maxHealth);
                OnChange?.Invoke();
            }
        }
    }
    
    // 重置血量
    public virtual void Reset()
    {
        current = initial;
    }

    protected void Awake()
    {
        // 初始化血量
        current = initial;
    }
}
