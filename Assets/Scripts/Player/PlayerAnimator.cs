using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [Serializable]
    public class ForcedTransition       // 为什么要搞这个内部类，为了不让状态机连线变多
    {
        public int fromStateId;         // 切换状态时是从哪个状态机来的
        public int animatorLayer;       // 哪一个动画层
        public string toAnimationState; // 要变到哪个动画
    }
    public List<ForcedTransition> forcedTransitions;// 这是我们的动画列表，等一会要在Unity中给它添加一些内容
    
    protected Dictionary<int, ForcedTransition> m_forcedTransisions;    // 动画状态的字典，键是fromStateId，值是对应的ForcedTransition
    
    // 与动画机中相对应的变量名
    [Header("Parameters Names")] 
    public string stateName = "State";
    public string lastStateName = "Last State";
    public string lateralSpeedName = "Lateral Speed";
    public string verticalSpeedName = "Vertical Speed";
    public string lateralAnimationSpeedName = "Lateral Animation Speed";
    public string healthName = "Health";
    public string jumpCounterName = "Jump Counter";
    public string isGroundedName = "Is Grounded";
    public string isHoldingName = "Is Holding";
    public string onStateChangedName = "On State Changed";
    
    //上面的十个属性对应的十个hash，用来切换到确切的动画状态
    protected int m_stateHash;
    protected int m_lastStateHash;
    protected int m_lateralSpeedHash;
    protected int m_verticalSpeedHash;
    protected int m_lateralAnimationSpeedHash;
    protected int m_healthHash;
    protected int m_jumpCounterHash;
    protected int m_isGroundedHash;
    protected int m_isHoldingHash;
    protected int m_onStateChangedHash;
    
    // 这里是我们实际上参与运行的一些变量
    [Header("Settings")] 
    public float minLateralAnimationSpeed = 0.5f;   // 最短动画速度

    protected Player m_player;
    
    public Animator animator;

    protected void Start()
    {
        // 初始化这些东西
        // 先进入这个函数看看它都干了什么
        InitializePlayer();
        // 同样的，再进入这个函数看看它干了些什么
        InitializedForcedTransitions();
        // 哈希变量的初始化
        InitializedParametersHash();
        // 初始化触发
        InitializedAnimatorTrigger();
        // 随后我们去看LateUnpdate
    }
    
    protected void LateUpdate()
    {
        // 每一帧最后的时候重新设置一下这些变量，因为动画要随状态的改变而改变，而状态改变是在Update里面进行的，所以这里要在LateUpdate里面去改变动画机的状态，避免动画机状态改变不及时的问题。
        HandleAnimatorParameters();
    }
    
    protected virtual void InitializePlayer()
    {
        m_player = GetComponent<Player>();
        // 这里弄一个委托，在动画变化的时候加入HandleForcedTransitions函数监听。
        m_player.states.events.onChange.AddListener(HandleForcedTransitions);   
        // 要注意UnityEvent和 C# 中event的不同
    }
    
    protected virtual void InitializedForcedTransitions()
    {
        // 首先我们的字典是没有初始化的，它是空的，所以我们必须new一个用。
        m_forcedTransisions = new Dictionary<int, ForcedTransition>();
        // 遍历我们在Unity中设置好的这个list，看看里面有没有有用的信息
        foreach (var transition in forcedTransitions)
        {
            // 如果我们的字典里面不包含这个动画状态，那就把它加入进去。
            if (!m_forcedTransisions.ContainsKey(transition.fromStateId))
            {
                m_forcedTransisions.Add(transition.fromStateId, transition);
            }
        }
    }

    protected virtual void InitializedParametersHash()
    {
        // 对应的将animator中变量的名称都转换成哈希值，可以性能优化：
        // 因为 Animator 内部使用哈希值来查找参数，使用参数名时，每次设置参数都需要进行字符串比较，而使用哈希值可以直接查找，避免了字符串比较的开销。
        m_stateHash = Animator.StringToHash(stateName);
        m_lastStateHash = Animator.StringToHash(lastStateName);
        m_lateralSpeedHash = Animator.StringToHash(lateralSpeedName);
        m_verticalSpeedHash = Animator.StringToHash(verticalSpeedName);
        m_lateralAnimationSpeedHash = Animator.StringToHash(lateralAnimationSpeedName);
        m_healthHash = Animator.StringToHash(healthName);
        m_jumpCounterHash = Animator.StringToHash(jumpCounterName);
        m_isGroundedHash = Animator.StringToHash(isGroundedName);
        m_isHoldingHash = Animator.StringToHash(isHoldingName);
        m_onStateChangedHash = Animator.StringToHash(onStateChangedName);
    }

    protected virtual void InitializedAnimatorTrigger()
    {
        // 在状态变化时，我们要切换动画的状态，所以给它加入一个监听函数。
        // 这里使用了匿名函数的方式设置了监听函数
        // 它干了什么呢？就是在状态变化时，将动画机中的“onStateChanged”trigger变量改变，达到动画切换的目的。
        m_player.states.events.onChange.AddListener(() => animator.SetTrigger(m_onStateChangedHash));
    }
    
    // 动画变化时执行的函数
    protected virtual void HandleForcedTransitions()
    {
        // 这里需要知道它最后一个状态是什么。这里获取它的索引。
        var lastStateIndex = m_player.states.lastIndex;

        if (m_forcedTransisions.ContainsKey(lastStateIndex))
        {
            var layer = m_forcedTransisions[lastStateIndex].animatorLayer;
            animator.Play(m_forcedTransisions[lastStateIndex].toAnimationState, layer);
        }
    }
    
    protected virtual void HandleAnimatorParameters()
    {
        // 侧向速度的动画要随侧向速度的改变而改变，那么就需要拿到它的模长来进行比较
        var lateralSpeed = m_player.lateralVelocity.magnitude;
        // 这里我们用了垂直速度，但是我们没有定义它，其实它和侧向速度一样，等一会我们去定义它
        var verticalSpeed = m_player.verticalVelocity.y;
        // 动画速度也需要进行调整，这里我们根据侧向速度与最高速度的比例进行调整。
        var lateralAnimationSpeed = Mathf.Max(minLateralAnimationSpeed, lateralSpeed / m_player.stats.current.topSpeed);
       
        // 这里就是设置对应的参数以改变动画了。这么多的动画参数设置，是为了实现更加真实、流畅、交互性强的动画效果
        animator.SetInteger(m_stateHash, m_player.states.index);
        animator.SetInteger(m_lastStateHash, m_player.states.lastIndex);
        animator.SetFloat(m_lateralSpeedHash, lateralSpeed);
        animator.SetFloat(m_verticalSpeedHash, verticalSpeed);
        animator.SetFloat(m_lateralAnimationSpeedHash, lateralAnimationSpeed);
        animator.SetInteger(m_jumpCounterHash, m_player.jumpCounter);
        animator.SetBool(m_isGroundedHash, m_player.isGrounded);
        animator.SetBool(m_isHoldingHash, m_player.holding);
    }
}
