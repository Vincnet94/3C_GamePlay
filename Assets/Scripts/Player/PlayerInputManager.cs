using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public InputActionAsset actions; // 你可以理解为action的集合，所有的action都在这里，可以通过名称去获取对应的action。

    protected InputAction m_movement;

    // 要捕捉哪些操作
    protected virtual void CacheActions()
    {
        m_movement = actions["Movement"];
    }
    
    protected virtual void Awake()
    {
        // 一开始时我们就要把 要捕捉的动作 给加进去
        CacheActions();
    }
    
    protected virtual void Start()
    {
        // 先要激活才能用，硬性规定
        actions.Enable();
    }
    
    protected virtual void Update()
    {
        
    }

    protected void OnEnable()
    {
        actions?.Enable();
    }
 
    protected void OnDisable()
    {
        actions?.Disable();
    }
}