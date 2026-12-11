
public class EnemyIdle : EnemyStateBase
{
    
    public EnemyIdle(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        enemyController.stopMove();

        //********changed********* 动画在 onEnter 播一次（否则从 TRACK 切回 IDLE 会冻在行走动画的最后一帧）
        enemyController.playAnimation(enemyController.idleAnim);
    }

    public override void onFixedUpdate(float deltaTime)
    {
        enemyController.searchTimer -= deltaTime;
        if (enemyController.searchTimer > 0f) return;

        enemyController.searchTimer = enemyController.getSearchInterval();
        enemyController.searchTarget();

        if (enemyController.hasTarget) stateMachine.changeState(EnemyStateTypes.TRACK);
    }

    public override void onUpdate(float deltaTime)
    {
    }

    public override void onExit()
    {
        
    }
}
