using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 每一关只可能有一个计分器，所以是单例
public class LevelScore : Singleton<LevelScore>
{
    // 状态改变时的事件
    public UnityEvent<int> OnCoinsSet;
    public UnityEvent<bool[]> OnStarsSet;
    // 进入关卡后才会装载LevelScore，我们要通过这里面的监听改变数据，所以一定要等到LevelScore装载后才能用，那就需要事件来通知其他地方这里是否装载完毕了
    public UnityEvent OnScoreLoaded;
 
    protected Game m_game;
    protected GameLevel m_level;
  
    protected int m_coins;      // 金币数量
    protected bool[] m_stars = new bool[GameLevel.StarsPerLevel];    // 星星数量
    
    public int coins
    {
        get { return m_coins; }
        set
        {
            m_coins = value;
            // 获取金币，改变金币数量。改变金币数量时会发生一些事件（比如UI显示的数量改变），所以发送事件
            OnCoinsSet?.Invoke(m_coins);
        }
    }
    public bool[] stars => (bool[]) m_stars.Clone();      // 外部要获取星星到底有多少的时候调用的
    public float time { get; protected set; }
    public bool stopTime { get; set; } = true;      // 暂停的时候计时要停止，所以设置了这样的属性
    
    public virtual void Consolidate()
    {
        // 记录关卡不为空时
        if (m_level != null)
        {
            // 如果当前关卡记录的时间是0 或 这一把的时间小于记录时间
            if (m_level.time == 0 || time < m_level.time)
            {
                m_level.time = time;
            }
            // 金币比记录金币多时
            if (coins > m_level.coins)
            {
                m_level.coins = coins;
            }
            // 更新 星星
            m_level.stars = (bool[]) stars.Clone();
            // 请求存档
            m_game.RequestSaving();
        }
    }
    
    protected virtual void Start()
    {
        m_game = Game.instance;
        // 我们需要知道当前在哪一关里面
        m_level = m_game?.GetCurrentLevel();
        // 如果确实是在关卡场景里面了
        if (m_level != null)
        {
            // 把星星的数据拿到
            m_stars = (bool[]) m_level.stars.Clone();
        }
        
        // 通知装载完了
        OnScoreLoaded?.Invoke();
    }
    
    // 每帧更新时间
    protected void Update()
    {
        if (!stopTime)
        {
            time += Time.deltaTime;
        }
    }
}
