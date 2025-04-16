using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity<Player>
{
    public PlayerEvents playerEvents;
    public PlayerInputManager inputs { get; protected set; }
    public PlayerStatsManager stats { get; protected set; } // 这就是实体的属性，只不过我们特化了Player，以后怪物是不是也会有这个属性呢？
    
    public virtual void Accelerate(Vector3 direction)
    {
        // 先不管它怎么实现，总之就是要朝着传入的方向移动了
    }
}
