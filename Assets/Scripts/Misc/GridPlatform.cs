using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridPlatform : MonoBehaviour
{
    public Transform platform;   // 旋转的那个板
    public float rotationDuration = 0.5f;   // 旋转的时间
    
    protected bool m_clockwise = true;   // 正面朝上还是反面朝上
    
    // 我们要实现这个旋转过去的这个动画，就得用携程，不然会卡住
    public virtual void Move()
    {
        StopAllCoroutines();
        StartCoroutine(MoveRoutine());
    }
    
    protected IEnumerator MoveRoutine()
    {
        var elapsedTime = 0f;
        var rotationFrom = platform.localRotation;
        // 没啥好说的了，就是插值算旋转角度，正面朝上就转过去，反面朝上就转回来
        var rotationTo = Quaternion.Euler(0, 0, m_clockwise ? 180 : 0);
        m_clockwise = !m_clockwise;

        while (elapsedTime < rotationDuration)
        {
            elapsedTime += Time.deltaTime;
            platform.localRotation = Quaternion.Lerp(rotationFrom, rotationTo, elapsedTime / rotationDuration);
            yield return null;
        }
        
        // 注意别写错了
        platform.localRotation = rotationTo;
    }
    
    protected void Start()
    {
        // 根据玩家跳跃情况进行翻转，所以直接监听跳跃事件就行了
        FindObjectOfType<Player>().playerEvents.OnJump.AddListener(Move);
    }
}
