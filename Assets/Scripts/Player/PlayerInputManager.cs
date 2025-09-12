using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public InputActionAsset actions;    // 你可以理解为action的集合，所有的action都在这里，可以通过名称去获取对应的action。
    
    protected InputAction m_movement;
    protected InputAction m_run;
    protected InputAction m_jump;
    protected InputAction m_look;
    protected InputAction m_pause;
    protected InputAction m_spin;
    protected InputAction m_stomp;
    protected InputAction m_pickAndDrop;
    protected InputAction m_releaseLedge;
    protected InputAction m_grindBrake;
    protected InputAction m_dash;
    protected InputAction m_dive;
    protected InputAction m_crouch;
    protected InputAction m_airDive;
    protected InputAction m_glide;
    
    protected float m_movementDirectionUnlockTime;  // 设置一个时间，假如按键的时间短于它，那就不让物体移动，不要让物体太鬼畜
    protected float? m_lastJumpTime;    // 设置为可空类型，是为了更精确地表示 “跳跃时间未记录” 这一状态 以及 计算机对于浮点数无法表示绝对的零，可能0，0000001这样
    
    protected const float k_jumpBuffer = 0.15f;     // 常量，跳跃的间隔
    protected const string k_mouseDeviceName = "Mouse";
    
    protected Camera m_camera;          // 跟随人物的相机
    
    // 要捕捉哪些操作
    protected virtual void CacheActions()
    {
        m_movement = actions["Movement"];
        m_run = actions["Run"];
        m_jump = actions["Jump"];
        m_look = actions["Look"];
        m_pause = actions["Pause"]; 
        m_spin = actions["Spin"];
        m_stomp = actions["Stomp"];
        m_pickAndDrop = actions["PickAndDrop"];
        m_releaseLedge = actions["ReleaseLedge"];
        m_grindBrake = actions["Grind Brake"];
        m_dash = actions["Dash"];
        m_dive = actions["Dive"];
        m_crouch = actions["Crouch"];
        m_airDive = actions["AirDive"];
        m_glide = actions["Glide"];
    }
    
    
    // 显然我们要知道移动的话要往哪个方向移动，而且这是一个三维游戏，所以要拿到移动方向的三维向量
    public virtual Vector3 GetMovementDirection()
    {
        if (Time.time < m_movementDirectionUnlockTime)
        {
            return Vector3.zero;
        }
        
        // 这是InputAction，我们通过读取值的方式，拿到输入的二维向量，注意x是横向的，y是纵向的，对应到游戏的三位空间内，x对应x，y应该对应z，而三维的y则应该是0
        var value = m_movement.ReadValue<Vector2>();
        // 为了防止有些设备的一些细微输入我们要启用死区（比如手柄摇杆用时间长了有可能偏移位置，导致持续输入一个极小的值，如果把这个值直接关联到移动上，你就能发现人物在慢慢慢慢的往一个方向滑行）
        return GetAxisWithCrossDeadZone(value);
    }
    
    // 既然角色要移动，我们就要算出来相机要旋转的角度，设置相机旋转后的方向，让人物移动方向跟随相机朝向旋转，
    // 这里可以理解为相机充当角色眼睛，所以相机转向哪，角色将往哪走
    public virtual Vector3 GetMovementCameraDirection()
    {
        // 首先我们获取人物移动的方向
        var direction = GetMovementDirection();
        
        // 如果输入是有效输入
        if (direction.sqrMagnitude > 0)
        {
            // 我们拿到当前的rotation是一个 绕y轴正方向旋转m_camera.transform.eulerAngles.y度 的四元数
            var rotation = Quaternion.AngleAxis(m_camera.transform.eulerAngles.y, Vector3.up);
            
            // 我们知道，我们输入进来的direction是键盘wasd或者手柄摇杆给的一个值，它放在Vector3中是以 (x, 0, y) 的方式呈现的。
            // 那么既然要改变方向，我们肯定不能直接把键盘输入的值放进去改，而是键盘按了键，要计算出来一个改变后的方向
            // 四元数和向量相乘表示这个向量按照这个四元数进行旋转之后得到的新的向量。也就是说输入进来的这个向量要 绕y轴正方向旋转m_camera.transform.eulerAngles.y的角度
            // 相当于旋转向量
            direction = rotation * direction;
            // 我们只需要得到旋转后向量的方向就行了，因为人物的速度我们是要在人物属性中规定的，这里只需要方向，不需要长度。
            direction = direction.normalized;
        }

        return direction;
    }
    
    public virtual Vector3 GetLookDirection()
    {
        // 获取鼠标返回的值
        var value = m_look.ReadValue<Vector2>();
        
        // 判断是不是用鼠标进行的输入
        if (IsLookingWithMouse())
        {
            // 是的话就把鼠标输入返回
            return new Vector3(value.x, 0, value.y);
        }
        
        // 否则返回经过死区计算的值（比如手柄输入）
        return GetAxisWithCrossDeadZone(value);
    }
   
    public virtual bool IsLookingWithMouse()
    {
        // 判断鼠标是否正在激活该动作
        if (m_look.activeControl == null)
        {
            // 说明不是鼠标输入
            return false;
        }
        
        // 否则看看设备名是不是鼠标
        return m_look.activeControl.device.name.Equals(k_mouseDeviceName);
    }
    
    // 这是为了在后空翻时锁定移动操作，不锁定移动会出问题
    public virtual void LockMovementDirection(float duration = 0.25f)
    {
        m_movementDirectionUnlockTime = Time.time + duration;
    }
    
    
    public virtual bool GetJumpDown()
    {
        // 当上次跳跃的时间不为空时 且 按键持续时间在范围内
        if (m_lastJumpTime != null && Time.time - m_lastJumpTime < k_jumpBuffer)
        {
            // 设置上次跳跃时间为空
            m_lastJumpTime = null;
            // 能跳
            return true;
        }
        
        // 否则不能跳
        return false;
    }
    public virtual bool GetRun() => m_run.IsPressed();
    public virtual bool GetRunUp() => m_run.WasReleasedThisFrame();
    public virtual bool GetJumpUp() => m_jump.WasReleasedThisFrame();      // 检测这一帧跳跃键是否松开
    public virtual bool GetPauseDown() => m_pause.WasPressedThisFrame();      // 返回是否按下
    public virtual bool GetSpinDown() => m_spin.WasPressedThisFrame();
    public virtual bool GetStompDown() => m_stomp.WasPressedThisFrame();
    public virtual bool GetPickAndDropDown() => m_pickAndDrop.WasPressedThisFrame();
    public virtual bool GetReleaseLedgeDown() => m_releaseLedge.WasPressedThisFrame();
    public virtual bool GetGrindBrake() => m_grindBrake.WasPressedThisFrame();
    public virtual bool GetDashDown() => m_dash.WasPressedThisFrame();
    public virtual bool GetDive() => m_dive.IsPressed();
    public virtual bool GetCrouchAndCrawl() => m_crouch.IsPressed();
    public virtual bool GetAirDive() => m_airDive.WasPressedThisFrame();
    public virtual bool GetGlide() => m_glide.IsPressed();
    
    
    // 获取经过十字形死区（Cross Dead Zone）处理后的三维向量
    protected virtual Vector3 GetAxisWithCrossDeadZone(Vector2 axis)
    {
        // 获取默认配置文件里面的死区数据，如果想修改这个值，需要在InputSystem模块设置里面新建一个配置文件进行修改，一般我们是不修改，默认0.125
        var deadZone = InputSystem.settings.defaultDeadzoneMin;
        
        // 如果输入的值比死区大，那么说明它是有效输入，否则是无效输入
        axis.x = Mathf.Abs(axis.x) > deadZone ? RemapToDeadzone(axis.x, deadZone) : 0;
        axis.y = Mathf.Abs(axis.y) > deadZone ? RemapToDeadzone(axis.y, deadZone) : 0;
        
        // 虽然我们总说C#中要注意减少new的使用，但是有时候就是无法避免的，这里要返回一个Vector3，不用new那上哪去找一个Vector3来呢？
        return new Vector3(axis.x, 0, axis.y);
    }
    
    // 校正受死区影响的输入值
    protected float RemapToDeadzone(float value, float deadzone)
    {
        // 由于死区的输入是无效的，所以我们要换算一下有效输入的比例，你可以画个数轴看看，假设死区是0.1，那么在[0, 1]上，有效的输入区间是[0.1, 0.9]，如果我们拿到一个输入是0.6，显然我们需要换算一下它在有效输入区间上的比例是多少，所以让它们都减去死区的值，就能算出来了。
        // 当 value > 0, 有效输入区间为[deadzone, 1]
        // 当 value < 0, 有效输入区间为[-1, -deadzone]
        return (value - (value > 0 ? -deadzone : deadzone)) / (1-deadzone);
    }
    
    
    protected virtual void Awake()
    {
        // 一开始时我们就要把 要捕捉的动作 给加进去
        CacheActions();
    }
    
    protected virtual void Start()
    {
        // 基于tag 查找 Camera 组件，类似 GameObject.FindWithTag
        m_camera = Camera.main;
        // 先要激活才能用，硬性规定
        actions.Enable();
    }
    
    protected virtual void Update()
    {
        // 持续检测是否按下跳跃键
        if (m_jump.WasPressedThisFrame())
        {
            // 按下的时候就更新跳跃时间
            m_lastJumpTime = Time.time;
        }
    }

    protected void OnEnable() => actions?.Enable();
    protected void OnDisable() => actions?.Disable();
}