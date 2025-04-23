using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    // 选择在哪个空间改变transform
    public Space space;
    public Vector3 eulars = new Vector3(0, -180, 0);
    
    protected void LateUpdate()
    {
        // 让挂了这个脚本的东西转
        transform.Rotate(eulars * Time.deltaTime, space);
    }
}
