
public class EnemyTrack : EnemyMoveState
{

    public EnemyTrack(enemy enemy) : base(enemy) { }

    public override void onEnter()
    {
        resetDir();
        animPlay();
    }

    public override void onFixedUpdate(float deltaTime)
    {
        if (!enemyController.hasTarget)
        {
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }


        enemyController.updateTrackDetection();
        enemyController.updatePath(deltaTime);

        enemyController.trackTarget(deltaTime);

        if(enemyController is Hecatia hecatia)
        {
            if(hecatia.canSpawn()) stateMachine.changeState(EnemyStateTypes.SPAWN_BALL);
            return;
        }
        if (enemyController.canBeginAttack()) stateMachine.changeState(EnemyStateTypes.ATTACK_POINT);
    }

    public override void onExit()
    {
    }
}
