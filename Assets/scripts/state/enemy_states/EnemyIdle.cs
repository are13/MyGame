
public class EnemyIdle : EnemyStateBase
{
    
    public EnemyIdle(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        enemyController.stopMove();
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
