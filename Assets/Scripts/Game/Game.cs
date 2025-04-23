using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

// 如你所见，Game就是单例类的一种，所以省的我们一遍遍的去写单例模式了，直接继承单例类就行了
public class Game : Singleton<Game>
{
    public int initialRetries = 3;
    
    public UnityEvent<int> OnRetriesSet;
    public UnityEvent OnSavingRequested;
    
    protected int m_retries;
    public int retries
    {
        get { return m_retries; }
        set
        {
            m_retries = value;
            OnRetriesSet?.Invoke(m_retries);
        }
    }

    public List<GameLevel> levels;
    
    // 从存档中读取出的一些数据
    protected int m_dataIndex;
    protected DateTime m_createAt;
    protected DateTime m_updateAt;

    public virtual void LoadState(int index, GameData data)
    {
        m_dataIndex = index;
        m_retries = data.retries;
        m_createAt = DateTime.Parse(data.createdAt);
        m_updateAt = DateTime.Parse(data.updateAt);

        for (int i = 0; i < data.levels.Length; i++)
        {
            // 读取存档中打过的关卡
            levels[i].LoadState(data.levels[i]);
        }
    }
    
    public static void LockCursor(bool value = true)
    {
        // 平台的判断，在pc上才有鼠标
#if UNITY_STANDALONE
        Cursor.visible = !value;
        Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
#endif
    }
    
    public virtual GameLevel GetCurrentLevel()
    {
        // 这里课里面每写咋加上去的，实际上在GameLoader里面加了一句话
        var scene = GameLoader.instance.currentScene;
        return levels.Find((level) => level.scene == scene); 
    }
    
    // 既然要控制整个游戏的流程，那这个实例就不能被销毁，游戏关闭之前它必须一直存在
    protected override void Awake()
    {
        // 在父类的Awake下，我们要保证这个对象不在场景切换的时候被销毁，加上下面的控制方法。
        base.Awake();
        
        retries = initialRetries;
        DontDestroyOnLoad(gameObject);
    }
    
    // 关卡是一个列表，所以我们要拿到当前关卡的索引值
    public virtual int GetCurrentLevelIndex()
    {
        var scene = GameLoader.instance.currentScene;
        return levels.FindIndex((level) => level.scene == scene);
    }

    public virtual void UnlockNextLevel()
    {
        // 索引值加一，下一关
        var index = GetCurrentLevelIndex() + 1;
        // 不越界的时候就解锁
        if (index >= 0 && index < levels.Count)
        {
            levels[index].locked = false;
        }
    }
    
    public virtual LevelData[] ToLevelData()
    {
        // 所有的Level数据都需要存储，每一个Level都要变成数据存进去
        return levels.Select(level => level.ToData()).ToArray();
    }

    public virtual GameData ToData()
    {
        // 新建一个游戏数据对象返回去让Saver存储
        return new GameData()
        {
            retries = m_retries,
            // Level的数据也是单独的，所以同样的需要一个函数来做
            levels = ToLevelData(),
            createdAt = m_createAt.ToString(),
            updateAt = DateTime.UtcNow.ToString()
        };
    }

    public virtual void RequestSaving()
    {
        // 掉Saver的Save函数，但是我们需要把当前的数据处理好
        GameSaver.instance.Save(ToData() ,m_dataIndex);
        OnSavingRequested?.Invoke();
    }
}

