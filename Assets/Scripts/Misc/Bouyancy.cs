using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 要做浮力那肯定得有刚体，因为这是物理学相关的玩意
[RequireComponent(typeof(Rigidbody))]
public class Bouyancy : MonoBehaviour
{
    // 浮力的大小
    public float force = 10f;
    
    protected Rigidbody m_rigidbody;
    
    protected void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    protected void OnTriggerStay(Collider other)
    {
        // 就是说箱子在水里的时候
        if (other.CompareTag(GameTags.VolumeWater))
        {
            // 检测一下箱子在水面以下时
            if (transform.position.y < other.bounds.max.y)
            {
                // 越深浮力越大，所以这里算一下深度影响的倍乘系数，这个Clamp01就是限制得到的结果在 [0, 1] 中
                var multipler = Mathf.Clamp01(other.bounds.max.y - transform.position.y);
                // 浮力大小
                var bouyancy = Vector3.up * force * multipler;
                // 给箱子的刚体加力
                m_rigidbody.AddForce(bouyancy);
            }
        }
    }
}
