
/// <summary>
/// 受击：停下来播受击。
/// 退出方式两种：① 动画事件 endHurting（fly/hurt.anim 有，enemy.endHurting 里切回 TRACK）
///              ② 兜底计时 hurtStateTime
/// </summary>
public class EnemyHurt : EnemyStateBase
{

    float timer;

    public EnemyHurt(enemy enemy):base(enemy){}

    public override void onEnter()
    {
        enemyController.stopMove();
        enemyController.playAnimation(enemyController.hurtAnim, 0f);

        timer = enemyController.hurtStateTime;
    }

    //hurt -> idle/track
    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        stateMachine.changeState(enemyController.hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public override void onExit()
    {
    }
}
