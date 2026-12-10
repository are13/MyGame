
using UnityEngine;

/// <summary>
/// 受击：停下来播受击。
/// 退出方式两种：① 动画事件 endHurting（fly/hurt.anim 有，enemy.endHurting 里切回 TRACK）
///              ② 兜底计时 hurtStateTime（Goblin/Cirno 没有这个事件）
/// </summary>
public class EnemyHurt : EnemyStateBase
{

    static readonly int isHurtingHash = Animator.StringToHash("isHurting");

    float timer;

    public EnemyHurt(enemy enemy):base(enemy){}

    public override void onEnter()
    {
        //********changed********* LivingEntity.hurt 里的 SetBool 是注释掉的，受击表现由这个状态负责
        enemyController.stopMove();
        enemyController.animator.SetBool(isHurtingHash, true);

        timer = enemyController.hurtStateTime;
    }

    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        stateMachine.changeState(enemyController.hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public override void onExit()
    {
        enemyController.animator.SetBool(isHurtingHash, false);
    }
}
