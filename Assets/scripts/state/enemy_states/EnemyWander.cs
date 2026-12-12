
public class EnemyWander : EnemyMoveState
{

    public EnemyWander(enemy enemy) : base(enemy){}

    public override void onEnter()
    {
        resetDir();

        if (enemyController.wanderTimer > 0 || !enemyController.beginWander())
        {
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }

        animPlay();
    }

    public override void onFixedUpdate(float deltaTime)
    {

        // enemyController.searchTarget();
        if (enemyController.hasTarget)
        {
            stateMachine.changeState(EnemyStateTypes.TRACK);
            return;
        }

        enemyController.searchTimer -= deltaTime;
        if (enemyController.searchTimer <= 0f)
        {
            enemyController.searchTimer = enemyController.getSearchInterval();
            enemyController.searchTarget();
        }

        if (!enemyController.tryWander(deltaTime)) stateMachine.changeState(EnemyStateTypes.IDLE);
    }

    public override void onExit()
    {
        enemyController.onWanderExit();
    }
}
