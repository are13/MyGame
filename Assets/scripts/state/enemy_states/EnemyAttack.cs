

public class EnemyAttack : EnemyStateBase
{

    float timer;

    public EnemyAttack(enemy enemy) : base(enemy) { }

    public override void onEnter()
    {
        // if (!enemyController.hasAttackAnimation)
        // {
        //     // enemyController.dealDamage();
        //     // timer = 0.05f;
        //     // stateMachine.changeState(EnemyStateTypes.IDLE);
        //     // return;


        // }

        // timer = tim
        timer = enemyController.attackDuration;
        if (enemyController.hasAttackAnimation)
        {
            enemyController.playAnimation(enemyController.attackAnim);
        }
    }

    //attack -> track/idle
    public override void onFixedUpdate(float deltaTime)
    {
        if (enemyController.canAttack())
        {
            enemyController.playAnimation(enemyController.attackAnim);
            enemyController.setAttacking();
            enemyController.dealDamage();
        }


        if (enemyController.shouldAttackEnd() || timer <= 0)
            stateMachine.changeState(enemyController.hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);


        timer -= deltaTime;
    }

    public override void onExit()
    {
        enemyController.onAttackFinished();
    }
}
