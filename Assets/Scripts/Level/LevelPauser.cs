using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LevelPauser : Singleton<LevelPauser>
{
    // 暂停时和恢复时发送的事件
    public UnityEvent OnPause;
    public UnityEvent OnResume;
    
    // 暂停时弹出的暂停界面是哪一个，在Unity里面拖给他
    public UIAnimator pauseScreen;
    
    // 这个时候能不能暂停
    public bool canPause { get; set; }
    // 是否已经暂停了
    public bool isPaused { get; protected set; }
    
    // 暂停操作
    public virtual void Pause(bool value)
    {
        // 如果输入的值和是否暂停的值不同，才需要改变状态
        if (isPaused != value)
        {
            // 如果没有暂停，那就是要暂停
            if (!isPaused)
            {
                // 先解锁鼠标，因为在游戏中鼠标是要被锁住的
                Game.LockCursor(false);
                // 切换暂停状态标记
                isPaused = true;
                // 暂停
                Time.timeScale = 0;
                // 激活暂停窗口
                pauseScreen.SetActive(true);
                // 发送暂停窗口显示时的事件
                pauseScreen?.Show();
                OnPause?.Invoke();
            }
            // 否则就是要取消暂停
            else
            {
                // 先锁定鼠标
                Game.LockCursor();
                // 恢复状态
                isPaused = false;
                Time.timeScale = 1;
                pauseScreen?.Hide();
                OnResume?.Invoke();
            }
        }
    }
}
