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
        // 人物在转身时需要阻力，这样看起来更加平滑真实，那么什么时候能转身呢？肯定是在地面的时候
        // 在地面上转身又分为走路和跑步，那跑的时候转身肯定和走的时候不一样，我们就需要用到上文设置好的系数了。
        var turningDrag = isGrounded && inputs.GetRun() ? stats.current.runningTurnnignDrag : stats.current.turningDrag;
        
        // 加速度，在地面上时人物的加速度应当是多少？这取决于人物是否在跑，当然这里的数值都在PlayerStats中预设好了，之后还可以通过Inspector窗口去修改。
        var acceleration = isGrounded && inputs.GetRun() ? stats.current.runningAcceleration : stats.current.acceleration;
        // 最终加速度，那如果人物不在地面上，在空中时要采用空中的加速度，这时和之前计算出的加速度进行一次判断，到底是在空中，还是在地面。
        var finalAcceleration = isGrounded ? acceleration : stats.current.airAcceleration;
        
        // 最高的速度，速度当然是要变化的，不管是跑步还是走路都要加速，随后才能到达最高的速度，它要有一个过程。当然，人物移动的速度是有极限的。
        var topSpeed = inputs.GetRun() ? stats.current.runningTopSpeed : stats.current.topSpeed;
        
        // 我们只算出来这些数据是不够的，那既然要模拟这个由慢到快的过程，就需要更详细的去写，所以再来一个函数。
        Accelerate(direction, turningDrag, finalAcceleration, topSpeed);
    }
    
    public virtual void Accelerate(Vector3 direction, float turningDrag, float acceleration, float topSpeed)
    {
        // 同样的，由于算这些数据很费劲啊，如果输入的移动方向无效的话就不要算了

        // 要注意的是，一层一层往上看，我们传进来的这个direction是个单位向量，而且它的y值是0，也就是说它实际上是我们要达到的目标朝向。
        // 但是我们就一定要转到direction所指的方向去吗？
        // 不是的，我们只是目标是这个方向，然后给人物这个方向的加速度，让人物自己去转动，一旦我们的输入停止，加速度就不加了，这样它就可以平滑的转向移动了。

        if (direction.sqrMagnitude > 0)
        {
            // 这个speed是direction与侧向速度的点积，很容易发现两个向量的y值都是0，所以得到的speed实际上是xz面上这两个向量夹角的余弦值。
            // 这个余弦值 如果 等于-1，说明这两个向量方向相反，如果等于1，则说明它们方向相同，如果等于0，则说明是垂直的。
            // 这个lateralVelocity是侧向速度，它的方向代表惯性的方向，它的模长代表在这个方向上的速度。
            var speed = Vector3.Dot(direction, lateralVelocity);
            
            // 我这里没跟课程一样，我把这个变量命名为newVelocity，不要跟我们在类里声明的velocity重名，目的是方便理解这个velocity到底是什么东西。光说这个速率太朦胧太模糊了。
            // 我们这个新变量很容易看出来就是：传入的方向向量 * 算出的余弦值 实际上就是往这个方向加了长度。
            // 那你很容易看出来，direction是单位向量，乘以speed，也就是说newVelocity就是在输入方向上的速度，它的模长代表它在这个方向上的速度值。
            // 假设我们要转个小弯，那这个newVelocity实际上就是我们在新的方向上获得的速度向量。
            var newVelocity = direction * speed;
            // 这就很简单了，就是算了一个新向量出来，因为你毕竟要转向到新的方向上去，你得有个反方向调整，所以是 lateralVelocity - newVelocity
            // 比如，角色原本朝着左边移动，现在要转向右边，turningVelocity 就体现了从向左的速度转变到向右的速度过程中所需要的额外速度
            var turningVelocity = lateralVelocity - newVelocity;
            // 这是转向的阻力衰减，这和后面的Vector3.MoveTowards有关系，目的是平滑衰减
            var turningDelta = turningDrag * turningDragMultiplier * Time.deltaTime;
            // 目标最高速度，最高速度乘倍乘系数
            var targetTopSpeed = topSpeed * topSpeedMultiplier;

            
            // lateralVelocity.magnitude相当于lateralVelocity向量的模长，越长代表侧向速度越快
            // 让它和最高速度进行比较，如果没有到最高速度（那么可以对它进行加速）或者 它在倒退时（speed < 0 说明新的方向在原来方向的反方向）
            if (lateralVelocity.magnitude < targetTopSpeed || speed < 0)
            {
                // 让speed进行变化，每次变化的数值就是我们计算好的加速度乘以倍乘系数再乘以每一帧的时间间隔。
                // 说简单点就是 速度 = 加速度 * 时间 这里的时间是每一帧的时间。
                speed += acceleration * accelerationMultiplier * Time.deltaTime;
                // 这里目的是将speed钳制在这个给定的范围内，不能超出最高速度，有正负号的原因是速度是有方向的。
                speed = Mathf.Clamp(speed, -targetTopSpeed, targetTopSpeed);
            }
            
            // 由于speed发生了变化，我们需要更改新的方向上的速度
            newVelocity = direction * speed;
            // 平滑处理
            turningVelocity = Vector3.MoveTowards(turningVelocity, Vector3.zero, turningDelta);
            
            // 计算完成后，我们已经进行了一帧的转向相关的动作，那么此时就要修改一下我们的侧向速度。
            lateralVelocity = newVelocity + turningVelocity;
        }
    }
}
