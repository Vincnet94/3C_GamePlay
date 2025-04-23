using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameLevel
{
    // 本关是不是被锁住了
    public bool locked;
    // 这一关对应哪个场景
    public string scene;
    // 这一关的名字是什么
    public string name;
    // 这一关的描述是什么
    public string description;
    // 这一关的背景图片
    public Sprite image;
    
    // 我们固定每一关的星星只有三个
    public static readonly int StarsPerLevel = 3;
    
    public int coins { get; set; }
    public float time { get; set; }
    public bool[] stars { get; set; } = new bool[StarsPerLevel];
    
    public virtual void LoadState(LevelData data)
    {
        // 读取关卡数据并且赋值
        locked = data.locked;
        coins = data.coins;
        time = data.time;
        stars = data.stars;
    }
    
    // 这是格式化显示最佳时间用的函数，一会会用到的。
    public static string FormattedTime(float time)
    {
        var minutes = Mathf.FloorToInt(time / 60f);
        var seconds = Mathf.FloorToInt(time % 60f);
        var milliseconds = Mathf.FloorToInt((time / 100f) % 100);
        
        return minutes.ToString("0") + "'" + seconds.ToString("00") + "\"" + milliseconds.ToString("00");
    }
    
    public virtual LevelData ToData()
    {
        // 没什么好说的了，就是返回一个对应的LevelData对象
        return new LevelData()
        {
            locked = this.locked,
            coins = this.coins,
            time = this.time,
            stars = this.stars
        };
    }
}
