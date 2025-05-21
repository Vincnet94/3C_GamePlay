using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    // 既然要控制流程，那肯定要拿到这个实例
    protected Game m_game => Game.instance;
    // 我们需要制作一个用来换场景的类，显然它也得是一个单例
    protected GameLoader m_loader => GameLoader.instance;
    
    // 在Controller内实现 场景更换 的方法
    public virtual void LoadScene(string scene)
    {
        m_loader.Load(scene);
    }
    
    public virtual void AddRetries(int amount) => m_game.retries += amount;
}
