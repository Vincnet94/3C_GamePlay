using UnityEngine;

// 这是实体类，玩家也是实体，怪物也是实体，箱子也是实体，所以要抽象
public abstract class Entity : MonoBehaviour
{
}

// 搞泛型就是为了方便之后的 Player 类和一个 Monster 类，它们都继承自 Entity<Player> 和 Entity<Monster>
public abstract class Entity<T> : Entity where T : Entity<T>
{
}