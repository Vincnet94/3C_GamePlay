using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class LevelStarter : Singleton<LevelStarter>
{
    // 在游戏开始时，需要将玩家定身不能操作一段时间，这里就是时间长短
    public float enablePlayerDelay = 1f;
    // 关卡开始的时候发送的事件
    public UnityEvent OnStart;
    // 获取游戏暂停的单例
    protected LevelPauser m_pauser => LevelPauser.instance;
    // 因为我们要在游戏开始时控制玩家的操作，所以就要控制Player，那么需要一个level脚本获取到Player
    protected Level m_level => Level.instance;
    // 游戏当然需要计分，所以也需要计分的工具
    protected LevelScore m_score => LevelScore.instance;

    protected virtual IEnumerator Routinue()
    {
        // 首先要锁住鼠标，因为已经进入关卡了
        Game.LockCursor();
        // 然后让玩家的操作失效，在刚开始这段时间内让玩家定身
        m_level.player.controller.enabled = false;
        m_level.player.inputs.enabled = false;
        // 经过等待的时间，也就是让场景中的所有东西都准备好了之后
        yield return new WaitForSeconds(enablePlayerDelay);
        // 让计分器开始计时
        m_score.stopTime = false;
        // 恢复玩家的操作
        m_level.player.controller.enabled = true;
        m_level.player.inputs.enabled = true;
        // 此时就是能暂停的了
        m_pauser.canPause = true;
        // 发送游戏开始的事件
        OnStart?.Invoke();
    }
    // 需要在start里面新建一个携程去处理相关的逻辑
    protected void Start()
    {
        StartCoroutine(Routinue());
    }
}
