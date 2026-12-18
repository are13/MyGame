public class EnemySpawnBall : EnemyStateBase
{

    float timer;
    Hecatia hecatia;

    public EnemySpawnBall(enemy enemy):base(enemy){}

    public override void onEnter()
    {
        if (enemyController is Hecatia hecatia)
        {
            this.hecatia = hecatia;
        }else return;

        hecatia.stopMove();

        //play particle
        timer = hecatia.spawnTime;
        hecatia.playSpawningAnim(true);
    }

    //spawn -> idle/track
    public override void onFixedUpdate(float deltaTime)
    {
        timer -= deltaTime;
        if (timer > 0f) return;

        hecatia.generateBall(true);
        stateMachine.changeState(enemyController.hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public override void onExit()
    {
        
        hecatia.resetSpawn();
        hecatia.playSpawningAnim(false);
        hecatia.resetAttackTimer();
    }
}
