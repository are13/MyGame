
public class EnemyAttackPoint : EnemyStateBase
{

    float timer;

    public EnemyAttackPoint(enemy enemy) : base(enemy){}
    
    //attackPoint -> attack
    public override void onEnter()
    {
        if (enemyController.hasAttackAnimation)
        {
            enemyController.stopMove();
            enemyController.playAnimation(enemyController.attackAnim, 0f);
        }

        enemyController.beginAttack();

        if (!enemyController.hasAttackAnimation)
        {
            stateMachine.changeState(EnemyStateTypes.ATTACK);
            return;
        }

        timer = enemyController.attackWindup;
    }


    //prevent from lacking
    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        stateMachine.changeState(EnemyStateTypes.ATTACK);
    }

    public override void onExit()
    {
        
    }
}
