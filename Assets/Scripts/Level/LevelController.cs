using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    // 金币数量当然要存储在计分器里面
    protected LevelScore m_score => LevelScore.instance;
    
    // 在Controller里面提供入口，具体的实现单独分开
    protected LevelFinisher m_finisher => LevelFinisher.instance;
    
    public virtual void AddCoins(int amount)
    {
        m_score.coins += amount;
    }

    public virtual void Exit()
    {
        m_finisher.Exit();
    }
    
    public virtual void Finish()
    {
        m_finisher.Finish();
    }
}
