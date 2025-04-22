using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LevelFinisher : Singleton<LevelFinisher>
{
    public float loadingDelay = 1f;
    // 要退出到哪个场景里面
    public string exitToScene;
    // 退出时发送的事件
    public UnityEvent OnExit;
    protected LevelPauser m_pauser => LevelPauser.instance;
    protected Level m_level => Level.instance;
    protected GameLoader m_loader => GameLoader.instance;

    protected virtual IEnumerator ExitRoutine()
    {
        // 先恢复游戏运行，为啥呢，因为要让这个暂停界面先消失再播放加载界面
        m_pauser.Pause(false);
        // 游戏到此就不能再暂停了
        m_pauser.canPause = false;
        // 停止检测玩家输入
        m_level.player.inputs.enabled = false;
        // 等一会让动画播完
        yield return new WaitForSeconds(loadingDelay);
        // 把鼠标显示出来
        Game.LockCursor(false);
        // 加载要去的场景
        m_loader.Load(exitToScene);
        OnExit?.Invoke();
    }
    public virtual void Exit()
    {
        // 首先退出的话场景里面一切东西都没用了，所以直接把所有的携程停了
        StopAllCoroutines();
        // 启动退出的携程
        StartCoroutine(ExitRoutine());
    }
}
