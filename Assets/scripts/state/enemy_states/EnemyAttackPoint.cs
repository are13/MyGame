
using System.Diagnostics;

public class EnemyAttackPoint : EnemyStateBase
{

    float timer;
    bool process = true;

    public EnemyAttackPoint(enemy enemy) : base(enemy) { }

    //attackPoint -> attack
    public override void onEnter()
    {

        timer = enemyController.beginAttack();
        process = timer > 0 ? true : false;
    }


    //prevent from lacking
    public override void onFixedUpdate(float deltaTime)
    {
        if (!process)
        {
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }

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
