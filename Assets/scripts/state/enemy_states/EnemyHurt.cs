
using UnityEngine;

/// <summary>
/// 受击。第 3 步只做"能进能出"：进入时播受击，下一个物理帧就回 TRACK。
/// 第 5 步会换成"等 endHurting 动画事件 / 可配置的受击硬直时间"。
/// </summary>
public class EnemyHurt : EnemyStateBase
{

    static readonly int isHurtingHash = Animator.StringToHash("isHurting");

    public EnemyHurt(enemy enemy):base(enemy){}

    public override void onEnter()
    {
        //********changed********* LivingEntity.hurt 里的 SetBool 被注释掉了，受击表现改由这个状态负责
        enemyController.stopMove();
        enemyController.animator.SetBool(isHurtingHash, true);
    }

    public override void onFixedUpdate(float deltaTime)
    {
        //********changed********* 先直接回追击，保证"被打一下就卡死"不会发生；硬直时长留给第 5 步
        if (enemyController.hasTarget) stateMachine.changeState(EnemyStateTypes.TRACK);
        else stateMachine.changeState(EnemyStateTypes.IDLE);
    }

    public override void onExit()
    {
        enemyController.animator.SetBool(isHurtingHash, false);
    }
}
