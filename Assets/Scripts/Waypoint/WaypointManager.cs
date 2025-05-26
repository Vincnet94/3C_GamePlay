using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointManager : MonoBehaviour
{
    public List<Transform> waypoints;    // 路径点列
    public WaypointMode mode;    // 巡逻模式
    public float waitTime;   // 每次巡逻到路径点后等待的时间
    
    protected bool m_changing;
    protected bool m_pong;
    
    protected Transform m_current;
    public Transform current
    {
        get
        {
            if (!m_current)
            {
                m_current = waypoints[0];
            }

            return m_current;
        }

        protected set { m_current = value; }
    }
    
    // 当前路径点在列表里的位置
    public int index => waypoints.IndexOf(current);
    
    // 到下一个路径点
    public virtual void Next()
    {
        // 如果已经在改变路径点了，就不能继续算了
        if (m_changing)
        {
            return;
        }
        
        // 如果是pingpong模式
        if (mode == WaypointMode.PingPong)
        {
            // false就往第二个点走
            if (!m_pong)
            {
                m_pong = (index + 1 == waypoints.Count);
            }
            else // true就往第一个点走
            {
                m_pong = (index - 1 >= 0);
            }

            var next = !m_pong ? index + 1 : index - 1;
            StartCoroutine(Change(next));
        }
        else if (mode == WaypointMode.Loop)
        {
            // 循环模式，从前到后循环列表，到最后一个的时候next就是0号位置
            if (index + 1 < waypoints.Count)
            {
                StartCoroutine(Change(index + 1));
            }
            else
            {
                StartCoroutine(Change(0));
            }
        }
        else if (mode == WaypointMode.Once)
        {
            // 走一次就从0开始走完列表就完了
            if (index + 1 < waypoints.Count)
            {
                StartCoroutine(Change(index + 1));
            }
        }
    }
    
    // 携程，改变路径点
    protected virtual IEnumerator Change(int toIndex)
    {
        m_changing = true;
        yield return new WaitForSeconds(waitTime);
        current = waypoints[toIndex];
        m_changing = false;
    }
}