using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floater : MonoBehaviour
{
    public float speed = 2f;
    public float amplitude = 0.5f;
    
    protected void LateUpdate()
    {
        // 就是通过sin函数来算它的y坐标
        var wave = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position += transform.up * wave * Time.deltaTime;
    }
}
