using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityStatsManager<T> : MonoBehaviour where T : EntityStats<T>
{
    public T[] stats; // 不用在意这个数组，如果有很多属性，才会用得到数组，现在我们只有一个属性，也就是说数组里面只有一个数据文件
    
    public T current { get; protected set; } // 谁的属性，PlayerStats or EnemyStats

    // 这就是改变属性，但是在之后很久我们都不会用到它，先不用理解它了，等用到的时候再回来看
    public virtual void Change(int to)
    {
        if (to >= 0 && to < stats.Length)
        {
            if (current != stats[to])
            {
                current = stats[to];
            }
        }
    }

    protected virtual void Start()
    {
        if (stats.Length > 0)
        {
            // 那么当前的属性默认就是数组第一个
            current = stats[0];
        }
    }
}