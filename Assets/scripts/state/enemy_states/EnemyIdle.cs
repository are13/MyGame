
using UnityEngine;

public class EnemyIdle : EnemyStateBase
{

    float idleTimer;

    public EnemyIdle(enemy enemy) : base(enemy) { }

    public override void onEnter()
    {
        enemyController.stopMove();

        enemyController.playAnimation(enemyController.idleAnim);

        // idleTimer = Mathf.Max(0.1f, enemyController.wanderGap);
    }

    //idle -> track/wander
    public override void onFixedUpdate(float deltaTime)
    {

        // enemyController.searchTarget();
        if (enemyController.hasTarget)
        {
            stateMachine.changeState(EnemyStateTypes.TRACK);
            return;
        }
        if (enemyController is Hecatia hecatia)
        {
            if (hecatia.canSpawn())
            {
                stateMachine.changeState(EnemyStateTypes.SPAWN_BALL);
                return;
            }
        }

        enemyController.searchTimer -= deltaTime;
        if (enemyController.searchTimer <= 0f)
        {
            enemyController.searchTimer = enemyController.getSearchInterval();
            enemyController.searchTarget();
        }

        // idleTimer -= deltaTime;
        enemyController.wanderTimer -= deltaTime;
        if (enemyController.wanderTimer <= 0f) stateMachine.changeState(EnemyStateTypes.WANDER);

    }

    public override void onUpdate(float deltaTime)
    {
    }

    public override void onExit()
    {

    }
}
