using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

// 要求使用这个脚本的时候对象上面必须挂载了CinemachineVirtualCamera
[RequireComponent(typeof(CinemachineVirtualCamera))]
public class PlayerCamera : MonoBehaviour
{
    // 先从最后的Start和Update函数看起
    
    public Player player;
    protected CinemachineVirtualCamera m_camera;
    protected Cinemachine3rdPersonFollow m_cameraBody;
    protected CinemachineBrain m_brain;

    protected Transform m_target;               // 摄像机要跟随的点
    protected float m_cameraDistance;           // 相机和物体间的距离
    protected float m_cameraTargetYaw;          // 偏航角
    protected float m_cameraTargetPitch;        // 俯仰角
    protected Vector3 m_cameraTargetPosition;   // 目标位置
    protected string k_targetName = "Player Follower Camera Target";    // 摄像机要跟随的点的名称是什么
    
    [Header("Camera Settings")]
    public float maxDistance = 15f;
    public float initialAngle = 20f;
    public float heightOffset = 1f;
    
    [Header("Orbit Settings")] 
    public bool canOrbit = true;                // 能不能根据轨道跟随物体
    public bool canOrbitWithVelocity = true;    // 能不能垂直滑动
    public float orbitVelocityMultiplier = 5f;  // 在轨道上滑动的速率倍数
    [Range(0, 90)] public float verticalMaxRotation = 80f;
    [Range(-90, 0)] public float verticalMinRotation = -20f;
    
    [Header("Following Settings")] 
    public float verticalUpDeadZone = 0.15f;
    public float verticalDownDeadZone = 0.15f;
    public float verticalAirUpDeadZone = 4f;
    public float verticalAirDownDeadZone = 0f;
    public float maxVerticalSpeed = 18f;
    public float maxVerticalAirSpeed = 100f;
    

    // 初始化组件
    protected virtual void InitializeComponents()
    {
        // 相机要跟随玩家移动，那就得有个Player，在上面声明
        if (!player)
        {
            // 因为这个游戏里只能有一个Player，所以就直接find获取。
            player = FindObjectOfType<Player>();
        }
       
        m_camera = GetComponent<CinemachineVirtualCamera>();    // 获取脚本挂载对象上的 CinemachineVirtualCamera
        m_cameraBody = m_camera.AddCinemachineComponent<Cinemachine3rdPersonFollow>();  // 相当于在 CinemachineVirtualCamera 的Body选择 3rdPersonFollow 
        m_brain = Camera.main.GetComponent<CinemachineBrain>(); // 拿到在主相机上添加的 CinemachineBrain 并保存，
    }

    // 初始化相机要跟随的目标
    protected virtual void InitializeFollower()
    {
        // 这里是新建了一个对象，也就是说选择 m_target 的位置是不知道在哪里的，要对他初始化才能用。
        m_target = new GameObject(k_targetName).transform;
        // 对它的位置进行初始化，肯定要跟随玩家，那就给他玩家的位置。
        m_target.position = player.transform.position;
    }

    // 初始化相机
    protected virtual void InitializeCamera()
    {
        // 摄像机要跟随哪个点，把我们做好的目标点给他。
        m_camera.Follow = m_target.transform;
        // 让摄像机看向哪个点，摄像机肯定要看向玩家。
        m_camera.LookAt = player.transform;
        
        // 重置一下摄像机相关参数
        Reset();
    }

    public virtual void Reset()
    {
        m_cameraDistance = maxDistance;
        m_cameraTargetPitch = initialAngle;
        m_cameraTargetYaw = player.transform.rotation.eulerAngles.y;
        m_cameraTargetPosition = player.unsizedPosition + Vector3.up * heightOffset; // 跟随的点就是player未变化高度前的坐标加上一个偏移量。我们不希望蹲下的时候相机也跟着往下突然移动。
        
        // 让相机先到人物那里去。
        MoveTarget();
        
        //如果UpdateMode设置为ManualUpdate，则从外部脚本显式调用此方法来更新虚拟摄像机并定位主摄像机。对于其他更新模式，此方法是自动调用的，不应该从其他地方调用。
        m_brain.ManualUpdate();
    }

    // 人物移动了，相机也要跟随移动
    protected virtual void MoveTarget()
    {
        // 设置目标点为相机跟随目标位置
        m_target.position = m_cameraTargetPosition;
        // 设置目标点的旋转参数，转换欧拉角为四元数，输入俯仰角，偏航角，翻滚角默认是0，因为相机不需要左右翻滚。
        m_target.rotation = Quaternion.Euler(m_cameraTargetPitch, m_cameraTargetYaw, 0f);
        // 摄影机将放置在距离手多远的位置
        m_cameraBody.CameraDistance = m_cameraDistance;
    }

    
    // 控制相机跟随的轨道 （实际功能是在有鼠标输入时控制相机的旋转与俯仰）
    protected virtual void HandleOrbit()
    {
        // 能不能根据轨道跟随物体
        if (canOrbit)
        {
            // 获取看向的朝向，在下面实现这个函数
            var direction = player.inputs.GetLookDirection();   // 等于new Vector3(value.x, 0, value.y);
            
            // 如果输入方向有效
            if (direction.sqrMagnitude > 0)
            {
                // 判断一下是否使用鼠标进行的输入
                var usingMouse = player.inputs.IsLookingWithMouse();
                // 如果是鼠标输入则返回 timeScale，否则返回 deltaTime
                float deltaTimeMultiplier = usingMouse ? Time.timeScale : Time.deltaTime;
                
                // 偏航角要和输入的值做加法
                m_cameraTargetYaw += direction.x * deltaTimeMultiplier;
                // 俯仰角做减法，你要做加法那就是反转鼠标上下了。
                m_cameraTargetPitch -= direction.z * deltaTimeMultiplier;
                // 限制俯仰角的范围，限制在俯仰角最小值和最大值之间
                m_cameraTargetPitch = ClampAngle(m_cameraTargetPitch, verticalMinRotation, verticalMaxRotation);
            }
        }
    }
    // 由于这个俯仰角是欧拉角，所以有可能出现转了超过360度的情况。
    protected virtual float ClampAngle(float angle, float min, float max)
    {
        // 要给它限制在 -360~360 之间
        if (angle < -360)
        {
            angle += 360;
        }

        if (angle > 360)
        {
            angle -= 360;
        }
        
        // 然后再限制它的角度
        return Mathf.Clamp(angle, min, max);
    }
    
    // 相机偏航变化要随着角色面对的方向进行旋转
    protected virtual void HandleVelocityOrbit()
    {
        // 当 可以通过侧向速度转换 并且 玩家在地面上
        if (canOrbitWithVelocity && player.isGrounded)
        {
            // 把玩家坐标从世界坐标转换到本地坐标
            var localVelocity = m_target.InverseTransformVector(player.velocity);
            // 改变偏航角
            m_cameraTargetYaw += localVelocity.x * orbitVelocityMultiplier * Time.deltaTime;
        }
    }
    
    // 其中用到的一些需要声明的变量就不赘述了，在上面都有声明
    protected virtual void HandleOffset()
    {
        // 获取目标点
        var target = player.unsizedPosition + Vector3.up * heightOffset;
        // 记录一下之前的目标点
        var previousPosition = m_cameraTargetPosition;
        // 获取目标的高度
        var targetHeight = previousPosition.y;
        
        // 如果玩家在地面上 或 能垂直跟踪的状态（之后的功能，现在用不上）
        if (player.isGrounded || VerticalFollowingStates())
        {
            // 目标点的高度 大于 之前的点的高度 + 安全距离（角色向上运动，如爬杆）
            if (target.y > previousPosition.y + verticalUpDeadZone)
            {
                // 算一下偏移量是多少
                var offset = target.y - previousPosition.y - verticalUpDeadZone;
                // 让目标高度加上偏移量
                targetHeight += Mathf.Min(offset, maxVerticalSpeed * Time.deltaTime);
            }
            // 角色向下运动，如爬杆
            else if (target.y < previousPosition.y - verticalDownDeadZone)
            {
                // 逻辑也是一样的
                var offset = target.y - previousPosition.y + verticalDownDeadZone;
                // 往下看肯定是负的
                targetHeight += Mathf.Max(offset, -maxVerticalSpeed * Time.deltaTime);
            }
        }
        // 在空中移动鼠标时，就要使用在空中的一套系数了。这就没什么好说的了，跟上面一样
        else if (target.y > previousPosition.y + verticalAirUpDeadZone)
        {
            var offset = target.y - previousPosition.y - verticalAirUpDeadZone;
            targetHeight += Mathf.Min(offset, maxVerticalAirSpeed * Time.deltaTime);
        }
        else if (target.y < previousPosition.y - verticalAirDownDeadZone)
        {
            var offset = target.y - previousPosition.y + verticalAirDownDeadZone;
            targetHeight += Mathf.Max(offset, -maxVerticalAirSpeed * Time.deltaTime);
        }
        
        // 最后把算完的值应用到相机的目标点上去
        m_cameraTargetPosition = new Vector3(target.x, targetHeight, target.z);
    }
    protected virtual bool VerticalFollowingStates()
    {
        // 先不管
        return false;
    }

    // 初始化一些参数
    protected void Start()
    {
        // 初始化组件
        InitializeComponents();
        // 初始化跟随操作
        InitializeFollower();
        // 初始化相机
        InitializeCamera();
    }

    // 初始化完事了，我们来看看每一帧都干了些什么
    protected void LateUpdate()
    {
        // 控制相机俯仰角、偏航角
        HandleOrbit();
        // 相机偏航变化要随着角色面对的方向进行旋转（偏航角）
        HandleVelocityOrbit();
        // 计算相机垂直移动的偏移量
        HandleOffset();
        
        // 改了那么多数据，要应用到相机上面去，让相机进行改变。
        MoveTarget();
    }
}
