using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fader : Singleton<Fader>
{
    // 渐变的速度
    public float speed = 1f;
    
    // 渐变控制的图片
    protected Image m_image;
    
    protected override void Awake()
    {
        base.Awake();
        // 拿到本身的这个图片
        m_image = GetComponent<Image>();
    }

    protected virtual IEnumerator FadeOutRoutine(Action onFinished)
    {
        // 调整这个图片的alpha值来达到显隐的效果
        while (m_image.color.a < 1)
        {
            // 如果不用携程，这里就会让程序卡住，所以用携程每帧的去改变这个图片的alpha值，不会卡住也达到了渐变的效果
            var color = m_image.color;
            color.a += speed * Time.deltaTime;
            m_image.color = color;
            yield return null;
        }
        // 执行完了就执行这个回调，即恢复玩家的操作
        onFinished?.Invoke();
    }

    protected virtual IEnumerator FadeInRoutine(Action onFinished)
    {
        // 这个跟上面的函数刚好就是反过来调整alpha值
        while (m_image.color.a > 0)
        {
            var color = m_image.color;
            color.a -= speed * Time.deltaTime;
            m_image.color = color;
            yield return null;
        }
        
        onFinished?.Invoke();
    }
    
    public void FadeOut(Action onFinished)
    {
        StopAllCoroutines();
        StartCoroutine(FadeOutRoutine(onFinished));
    }
    
    public void FadeIn(Action onFinished)
    {
        StopAllCoroutines();
        StartCoroutine(FadeInRoutine(onFinished));
    }
}
