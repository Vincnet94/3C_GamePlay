using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glider : MonoBehaviour
{
    // 那两个轨道特效
    public TrailRenderer[] trails;
    // 展开滑翔伞要用的时间
    public float scaleDuration = 0.7f;

    [Header("Audio Settings")] 
    public AudioClip openAudio;
    public AudioClip closeAudio;

    protected Player player;
    protected AudioSource m_audio;

    protected virtual void InitializePlayer()
    {
        if (!player)
        {
            player = GetComponentInParent<Player>();
        }
    }

    protected virtual void InitializeAudio()
    {
        if (!TryGetComponent(out m_audio))
        {
            m_audio = gameObject.AddComponent<AudioSource>();
        }
    }

    protected virtual void InitializeCallbacks()
    {
        // 监听滑翔伞状态以打开或关闭滑翔伞及播放对应的音效
        player.playerEvents.OnGlidingStart.AddListener(ShowGlider);
        player.playerEvents.OnGlidingStop.AddListener(HideGlider);
    }

    protected virtual void InitializeGlider()
    {
        // 初始化滑翔伞，首先关掉轨道特效，然后把滑翔伞的scale设置为0
        SetTrailsEmitting(false);
        transform.localScale = Vector3.zero;
    }

    protected virtual void ShowGlider()
    {
        // 打开滑翔伞，用携程来实现动画，不然会卡住
        StopAllCoroutines();
        StartCoroutine(ScaleGliderRoutine(Vector3.zero, Vector3.one));
        SetTrailsEmitting(true);
        m_audio.PlayOneShot(openAudio);
    }

    protected virtual void HideGlider()
    {
        // 关闭滑翔伞，就是反过来
        StopAllCoroutines();
        StartCoroutine(ScaleGliderRoutine(Vector3.one, Vector3.zero));
        SetTrailsEmitting(false);
        m_audio.PlayOneShot(closeAudio);
    }

    protected virtual void SetTrailsEmitting(bool value)
    {
        // 这就是播放轨道特效的
        if (trails == null) 
        {
            return;
        }

        foreach (var trail in trails)
        {
            trail.emitting = value;
        }
    }

    protected IEnumerator ScaleGliderRoutine(Vector3 fromScale, Vector3 toScale)
    {
        // 插值缩放滑翔伞
        var time = 0f;
        transform.localScale = fromScale;

        while (time < scaleDuration)
        {
            var scale = Vector3.Lerp(fromScale, toScale, time / scaleDuration);
            transform.transform.localScale = scale;
            time += Time.deltaTime;
            yield return null;
        }

        transform.localScale = toScale;
    }
    
    protected void Start()
    {
        InitializePlayer();
        InitializeAudio();
        InitializeCallbacks();
        InitializeGlider();
    }
}
