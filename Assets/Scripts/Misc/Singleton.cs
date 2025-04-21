using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 这是继承了MonoBehaviour的单例类，我们可能会有很多这样的管理类，管理游戏流程的，管理怪物刷新的等等
// 单例类的套路就是要有一个私有的静态的实例属性，有一个共有的静态的获取实例的方法，而它本身的构造函数是不能被调用的
// 虽然我们这里没写私有的无参构造，但要是你调用了单例类的构造函数，那就说明你根本不了解单例模式
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    // 这个泛型是谁呢？是确切的一个管理类的类型，比如我们要管理游戏的流程，那这个泛型就是Game类型，它必然是继承MonoBehaviour的，因为Game类型要继承这个单例类，就相当于是Mono的子类的子类。
    // 私有的实例
    protected static T m_instance;
    // 获取私有实例的方法
    public static T instance
    {
        get
        {
            // 我们知道，在Unity中的类不会调用构造函数，它们在被挂载到场景对象上的时候就会被实例化（也就是Awake的时候），那么我们先看看Awake函数
            // 因为管理类的实例已经产生了，但是我们没有给类中的成员赋值，所以第一次获取肯定是空的
            if (m_instance == null)
            {
                // 既然是单例类，场景中只会有一个这样的对象，那就把它找出来赋值给成员属性，这下就拿到这个单例实例了
                m_instance = FindObjectOfType<T>();
            }

            return m_instance;
        }
    }
    
    // 要注意子类必须要重写父类的Awake函数
    protected virtual void Awake()
    {
        // 如果场景中存在这个单例了，那就不能再生成实例了，当前Awake就是无效的，要把当前脚本挂载的gameObject删掉，留下场景中唯一的那个挂了管理类的gameObject
        if (instance != this)   // 这里是instance，不是m_instance，因为之前没有获取过instance的时候，m_instance是空的，不能保证场景里没有其他的实例。
        {
            Destroy(gameObject);
        }
    }
}
