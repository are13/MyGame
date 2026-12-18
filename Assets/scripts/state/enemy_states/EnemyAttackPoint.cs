
using System.Diagnostics;

public class EnemyAttackPoint : EnemyStateBase
{

    float timer;

    public EnemyAttackPoint(enemy enemy) : base(enemy){}
    
    //attackPoint -> attack
    public override void onEnter()
    {
        // if (enemyController.hasAttackAnimation)
        // {
        //     enemyController.stopMove();
        //     enemyController.playAnimation(enemyController.attackAnim, 0f);
        //     stateMachine.changeState(EnemyStateTypes.ATTACK);
        // }

        // if(!enemyController.beginAttack()) stateMachine.changeState(EnemyStateTypes.IDLE);

        timer = enemyController.beginAttack();
    }


    //prevent from lacking
    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        // if (enemyController is Hecatia hecatia)
        // {
        //     if (hecatia.getIsRising())
        //     {
        //         hecatia.moveBall();
        //         return;
        //     }
        // }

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
