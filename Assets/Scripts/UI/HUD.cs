using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public string retriesFormat = "00";
    public string heartsFormat = "0";
    public string coinsFormat = "000";

    [Header("UI Elements")] 
    public Text retires;
    public Text health;
    public Text coins;
    public Text timer;
    public Image[] starsImages;

    protected Game m_game;
    protected LevelScore m_score;
    protected Player m_player;
    
    protected float timerStep;
    protected static float timerRefreshRate = 0.1f;
    
    // 这都很简单，就是给对应的数据显示到HUD上面去
    protected virtual void UpdateCoins(int value)
    {
        coins.text = value.ToString(coinsFormat);
    }
    
    protected virtual void UpdateRetries(int value)
    {
        retires.text = value.ToString(retriesFormat);
    }
    
    // 血量直接拿player里的血量就行了
    protected virtual void UpdateHealth()
    {
        health.text = m_player.health.current.ToString(heartsFormat);
    }
    
    // 由于星星传的是bool数组，所以需要遍历，同时事件类型也需要设置为参数为bool[]的，我个人觉得使用整数控制星星会更加直观。
    protected virtual void UpdateStars(bool[] value)
    {
        for (int i = 0; i < starsImages.Length; i++)
        {
            starsImages[i].enabled = value[i];
        }
    }
    
    // 这里的工作是把时间显示到界面上，显示的是m_score.time
    protected virtual void UpdateTimer()
    {
        // 加上每帧的时间
        timerStep += Time.deltaTime;
        // 时间精确到0.1，所以时间步长大于0.1了才能加上去，不然一直在更改同样的值就没意义了
        if (timerStep >= timerRefreshRate)
        {
            timer.text = GameLevel.FormattedTime(m_score.time);
            // 每更新完时间说明步长已经大于0.1了，给它归零，重新开始计时
            timerStep = 0;
        }
    }
    
    // 在加完监听后需要刷新一下HUD上面的显示内容，保证HUD上的初始值正确
    public virtual void Refresh()
    {
        UpdateCoins(m_score.coins);
        UpdateRetries(m_game.retries);
        UpdateHealth();
        UpdateStars(m_score.stars);
    }
    
    // 在刚开始时，我们要初始化一些数据并且加监听
    protected void Awake()
    {
        m_game = Game.instance;
        m_score = LevelScore.instance;
        m_player = FindObjectOfType<Player>();
        // 在计分器加载后，就要给这些具体的数据改变的事件加监听。
        // 那么这里就用到了上面写的，在LevelScore加载完了才能改变这些数据
        m_score.OnScoreLoaded.AddListener(() =>
        {
            m_score.OnCoinsSet.AddListener(UpdateCoins);
            m_score.OnStarsSet.AddListener(UpdateStars);
            m_game.OnRetriesSet.AddListener(UpdateRetries);
            m_player.health.OnChange.AddListener(UpdateHealth);
            
            Refresh();
        });
    }

    protected virtual void Update()
    {
        // 这里是显示时间的，所以每帧计算一下刷新时间
        UpdateTimer();
    }
}
