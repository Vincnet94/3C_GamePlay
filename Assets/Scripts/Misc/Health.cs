using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public UnityEvent OnChange;     // 血量改变时发送的事件
    public UnityEvent OnDamage;
    
    public int initial = 3;         // 初始默认血量是多少
    public int maxHealth = 3;       // 最高血量是多少
    public float coolDown = 1f;     // 受击后的无敌时间
    
    protected int m_currentHealth;   // 当前血量是多少
    protected float m_lastDamageTime;    // 上次受击的时间
    
    public virtual bool isEmpty => current == 0;
    public virtual bool recovering => Time.time < m_lastDamageTime + coolDown;  // 是否在无敌时间内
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

    public virtual void Damage(int amount)
    {
        // 如果不在无敌时间内，就能扣血
        if (!recovering)
        {
            // 扣血 更新受击时间 发事件
            current -= Mathf.Abs(amount);
            m_lastDamageTime = Time.time;
            
            OnDamage?.Invoke();
        }
    }
    
    public virtual void Increase(int amount)
    {
        current += amount;
    }


    public virtual void Reset()
    {
        // 重置血量
        current = initial;
    }

    protected void Awake()
    {
        // 初始化血量
        current = initial;
    }
}
