using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 如果子类没有实现抽象基类中的所有抽象成员，那么子类必须用abstract修饰，使其成为一个抽象类，同样不能被实例化。
public abstract class PlayerState : EntityState<Player> 
{
}