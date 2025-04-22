using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable] // 注意我们要使用unity提供的序列化类，这里要保存的类必须是可序列化的
public class GameData
{
    public int retries;
    public LevelData[] levels; // 这代表每一关的数据，它又是什么呢？
    public string createdAt;
    public string updateAt;
    
    // 创建存档数据
    public static GameData Create()
    {
        // new 一个新的存档出来
        return new GameData()
        {
            // 这里的retries是在Game里面定义的
            retries = Game.instance.initialRetries,
            createdAt = DateTime.UtcNow.ToString(),
            updateAt = DateTime.UtcNow.ToString(),
            // 同样的，关卡也是在Game里面定义的
            levels = Game.instance.levels.Select((level) =>
            {
                return new LevelData()
                {
                    locked = level.locked
                };
            }).ToArray()
        };
    }
}
