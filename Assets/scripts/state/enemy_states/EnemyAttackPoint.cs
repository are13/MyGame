
using System.Diagnostics;

public class EnemyAttackPoint : EnemyStateBase
{

    float timer;

    public EnemyAttackPoint(enemy enemy) : base(enemy){}
    
    //attackPoint -> attack
    public override void onEnter()
    {

        timer = enemyController.beginAttack();
    }


    //prevent from lacking
    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        if (enemyController.attackPoint())
        {
            return;
        }


        stateMachine.changeState(EnemyStateTypes.ATTACK);
    }

    public override void onExit()
    {
        
    }
}
