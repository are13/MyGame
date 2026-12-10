
using UnityEngine;

public class EnemyDie : EnemyStateBase
{
    
    static readonly int hasDieHash = Animator.StringToHash("hasDie");

    float timer;

    public EnemyDie(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        enemyController.stopMove();
        enemyController.animator.SetBool(hasDieHash, true);

        enemyController.dropLoot();

        timer = enemyController.dieStateTime;
    }

    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        enemyController.releaseToPool();
    }

    public override void onExit()
    {
        enemyController.animator.SetBool(hasDieHash, false);

        timer = 0f;
    }
}
