using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLevelPause : MonoBehaviour
{
    protected Player m_player;
    protected LevelPauser m_pauser;

    protected void Start()
    {
        // 初始化这些对象
        m_player = GetComponent<Player>();
        m_pauser = LevelPauser.instance;
    }
    
    // 需要每帧的检测是否按下了暂停键
    protected virtual void Update()
    {
        if (m_player.inputs.GetPauseDown())
        {
            // 如果按了暂停键，那就要暂停，反之就是取消暂停，这时就用到了上面的Pause函数
            var value = m_pauser.isPaused;
            m_pauser.Pause(!value);
        }
    }
}
