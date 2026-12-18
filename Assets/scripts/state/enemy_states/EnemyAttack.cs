

using UnityEngine;

public class EnemyAttack : EnemyStateBase
{

    float timer;

    public EnemyAttack(enemy enemy) : base(enemy) { }

    public override void onEnter()
    {
        timer = enemyController.attackDuration;
        if (enemyController.hasAttackAnimation)
        {
            enemyController.playAnimation(enemyController.attackAnim);
        }

        enemyController.setAttacking();

    }

    //attack -> track/idle
    public override void onFixedUpdate(float deltaTime)
    {
        if (enemyController.canAttack())
        {
            enemyController.playAnimation(enemyController.attackAnim);
            enemyController.dealDamage();
        }


        if (enemyController.shouldAttackEnd() || timer <= 0)
        {
            Debug.Log("switched");
            stateMachine.changeState(enemyController.hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
        }


        timer -= deltaTime;
    }

    public override void onExit()
    {
        enemyController.onAttackFinished();
    }
}
