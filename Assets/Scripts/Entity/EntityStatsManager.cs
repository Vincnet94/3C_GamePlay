using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityStatsManager<T> : MonoBehaviour where T : EntityStats<T>
{
    public T[] stats;   // 不用在意这个数组，如果有很多属性，才会用得到数组，现在我们只有一个属性，也就是说数组里面只有一个数据文件
    public T current { get; protected set; }    // 谁的属性，PlayerStats or EnemyStats
}
