using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WaypointMode
{
    Loop, // 循环，不断地沿着几个路径点循环移动
    PingPong, // 像乒乓球一样在两个路径点之间来回移动
    Once // 只走一次，从最开始的路径点走到最后的路径点
}
