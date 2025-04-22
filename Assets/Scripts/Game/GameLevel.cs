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
}
