using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISaveCard : MonoBehaviour
{
    // 不管你点了新游戏还是加载游戏，都要切换到下一个场景了，所以这里要知道下一个场景是谁
    public string nextScene;

    [Header("Text Formatting")] // 这是显示在卡片上的信息的格式
    public string retiresFormat = "00";
    public string starsFormat = "00";
    public string coinsFormat = "000";
    public string dateFormat = "MM/DD/YY HH:MM";

    [Header("Containers")] // 这里是记录显示 有数据的卡片 还是 没数据的新游戏卡片
    public GameObject dataContainers;
    public GameObject emptyContainers;
    
    [Header("UI Elements")] // 这里就是对应的UI控件了，到时候挂载这个脚本到卡片预制体上面之后，要把对应的控件拖上
    public Text retires;
    public Text stars;
    public Text coins;
    public Text createAt;
    public Text updateAt;
    public Button loadButton;
    public Button deleteButton;
    public Button newGameButton;

    // 这张卡片在数组里的位置
    protected int m_index;
    // GameData就是游戏的存档类，它规定了存档里面有什么数据
    protected GameData m_data;
    
    // 当前卡片有没有存档数据
    public bool isFilled { get; protected set; }

    // 这里代表按钮的指令
    
    public virtual void Load()
    {
        // 我们要去Game中实现这个函数
        Game.instance.LoadState(m_index, m_data);
        // 随后切换下一个场景
        GameLoader.instance.Load(nextScene);
    }
    
    public virtual void Delete()
    {
        GameSaver.instance.Delete(m_index);
        Fill(m_index, null);
        EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);
    }
    
    // 如果没存档，那就要创建存档
    public virtual void Create()
    {
        // 在GameData里面创建存档
        var data = GameData.Create();
        // 创建完就保存一下
        GameSaver.instance.Save(data, m_index);
        // 然后把创建好的数据填充到存档卡片里面
        Fill(m_index, data);
        // 创建完就要显示data界面了，所以聚焦到loadButton上面
        EventSystem.current.SetSelectedGameObject(loadButton.gameObject);
    }
    
    // 填充存档数据
    public virtual void Fill(int index, GameData data)
    {
        m_index = index;
        // 存档数据是否填充，要看数据是否为空，为空则没有填充
        isFilled = data != null;
        // 对应的，把数据界面和空界面 设置活动状态
        dataContainers.SetActive(isFilled);
        emptyContainers.SetActive(!isFilled);
        // 同样的，设置按钮的可交互性
        loadButton.interactable = isFilled;
        deleteButton.interactable = isFilled;
        newGameButton.interactable = !isFilled;
        // 如果有数据，那就得显示到UI上
        if (data != null)
        {
            m_data = data;
            // 这里都是data.retries肯定是有问题的，我们后面再来改它
            retires.text = data.retries.ToString(retiresFormat);
            stars.text = data.retries.ToString(starsFormat);
            coins.text = data.retries.ToString(coinsFormat);
            createAt.text = DateTime.Parse(data.createdAt).ToString(dateFormat);
            updateAt.text = DateTime.Parse(data.updateAt).ToString(dateFormat);
        }
    }
    
    protected void Start()
    {
        // 给这些按钮加监听，具体实现回头再说
        loadButton.onClick.AddListener(Load);
        deleteButton.onClick.AddListener(Delete);
        newGameButton.onClick.AddListener(Create);
    }
}
