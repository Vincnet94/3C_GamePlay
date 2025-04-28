using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 要求必须有boxCollider才能挂载这个脚本
[RequireComponent(typeof(BoxCollider))]
public class ItemBox : MonoBehaviour, IEntityContact // 要继承实体接触的接口
{
    // 看一个类首先要看它在程序运行的时候都干了什么，所以首先去看生命周期函数
    
    public MeshRenderer itemBoxRenderer;
    public Material emptyItemBoxMaterial; 
    public Collectable[] collectables;      // 可收集物列表，在Unity中我们制作预制体的时候可以往里面添加各种道具装在箱子里
    
    protected int m_index;                  // collectables 的索引
    protected BoxCollider m_collider;
    protected Vector3 m_initializeScale;
    protected bool m_enabled = true;        // 标记箱子能否被顶
    
    [Space(15)]
    public UnityEvent onCollect;
    public UnityEvent onDisable;

    
    // 看看如何初始化可收集物
    protected virtual void InitializeCollectables()
    {
        // 遍历可收集物列表
        foreach (var collectable in collectables)
        {
            // 如果可收集物没有隐藏
            if (!collectable.hidden)
            {
                // 它在箱子里，不能被直接拿到了，让它失活
                collectable.gameObject.SetActive(false);
            }
            else 
            {
                // 隐藏了就把接触收集关掉，因为收集判断的碰撞体比箱子大
                collectable.collectOnContact = false;
            }
        }
    }
    
    // 开始
    protected void Start()
    {
        // 获取到脚本挂载对象身上的BoxCollider
        m_collider = GetComponent<BoxCollider>();
        // 记录初始化的大小
        m_initializeScale = transform.localScale;
        
        // 初始化可收集物
        InitializeCollectables();
    }

    
    // 再来看这个函数，它是继承接口后实现的函数，在实体发生了接触的时候要做什么
    public void OnEntityContact(Entity entity)
    {
        // 首先判断这个接触ItemBox的实体是不是玩家，是玩家才能弹出金币
        if (entity is Player player) 
        {
            // 玩家必须从下面跳起来顶这个box才行，所以向上的速度必须大于0，并且接触的地方是箱子的底部。
            // 这里按照课程的代码去写会有bug，如果起跳碰到箱子边缘，会一次触发多个金币，我这里改为必须是玩家的头顶碰到箱子的底部，就不会有这个bug了，
            // 原因是跳太高
            if (entity.velocity.y > 0 && entity.position.y + entity.height * 0.5f <= m_collider.bounds.min.y)
            { 
                // 那就进行金币的收集
                Collect(player);
            }
        }
    }
    // 收集
    public virtual void Collect(Player player)
    {
        // 如果这个箱子还能被顶，也就是说箱子里还有东西
        if (m_enabled)
        {
            // 我们不是设置了箱子内容物的一个list么，这个工作是等会在Unity里面完成的，假设我们往里面加了五个金币，顶出一个金币index就得+1，所以目前的index不能越界
            if (m_index < collectables.Length)
            {
                // 如果可收集物隐藏了，说明它在箱子里面，那就收集它
                if (collectables[m_index].hidden)
                {
                    collectables[m_index].Collect(player);
                }
                else 
                {
                    // 否则激活它
                    collectables[m_index].gameObject.SetActive(true);
                }
                
                // 最后调整index的值，保证它在正确的范围内
                m_index = Mathf.Clamp(m_index + 1, 0, collectables.Length);
                
                // 有没有收集事件，有就发送
                onCollect?.Invoke();
            }
            
            // 如果 index 和数组长度相等了，那说明箱子里东西没有了
            if (m_index == collectables.Length)
            {
                // 关闭箱子，让它不能再被顶了
                Disable();
            }
        }
    }
    // 让箱子不能再被使用了
    public virtual void Disable()
    {
        if (m_enabled)
        {
            m_enabled = false;
            // 换一个材质，箱子能被顶的时候是亮的么，不能被顶的时候就是灰色了
            itemBoxRenderer.sharedMaterial = emptyItemBoxMaterial;
            
            // 箱子失效有没有事件？有就发送
            onDisable?.Invoke();
        }
    }
}
