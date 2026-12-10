

public class EnemyAttack : EnemyStateBase
{

    float timer;

    public EnemyAttack(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        if (!enemyController.hasAttackAnimation)
        {
            enemyController.dealDamage();
            timer = 0.05f;
            return;
        }

        timer = enemyController.attackDuration;
    }

    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        stateMachine.changeState(enemyController.hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public override void onExit()
    {
        enemyController.onAttackFinished();
    }
}
