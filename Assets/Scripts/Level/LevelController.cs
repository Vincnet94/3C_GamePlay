using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    // 金币数量当然要存储在计分器里面
    protected LevelScore m_score => LevelScore.instance;
    
    public virtual void AddCoins(int amount)
    {
        m_score.coins += amount;
    }
}
