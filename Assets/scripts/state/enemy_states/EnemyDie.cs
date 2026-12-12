
public class EnemyDie : EnemyStateBase
{

    float timer;

    public EnemyDie(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        enemyController.stopMove();
        enemyController.playAnimation(enemyController.dieAnim, 0f);

        enemyController.dropLoot();

        timer = enemyController.dieStateTime;
    }

    //die -> animationTimer -> release
    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        enemyController.releaseToPool();
    }

    public override void onExit()
    {
        timer = 0f;
    }
}
