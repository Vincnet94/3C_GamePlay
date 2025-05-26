using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// 和UISaveList很像
public class UILevelList : MonoBehaviour
{
    public bool focusFirstElement = true;
    public UILevelCard card;
    public RectTransform container;
    
    protected List<UILevelCard> m_cardList = new List<UILevelCard>();
    
    protected void Awake()
    {
        var levels = Game.instance.levels;
        
        for (int i = 0; i < levels.Count; i++)
        {
            // 把关卡卡片都加到列表里面去
            m_cardList.Add(Instantiate(card, container));
            m_cardList[i].Fill(levels[i]);
        }
        
        // 是否选择第一个按钮
        if (focusFirstElement)
        {
            EventSystem.current.SetSelectedGameObject(m_cardList[0].play.gameObject);
        }
    }
}
