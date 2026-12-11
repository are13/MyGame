

public class EnemyWander : EnemyStateBase
{

    WalkingDirState lastDir;
    bool hasDir;

    public EnemyWander(enemy enemy) : base(enemy){}

    public override void onEnter()
    {

        hasDir = false;
        animPlay();

    }
    public override void onFixedUpdate(float deltaTime)
    {

        if (enemyController.hasTarget) stateMachine.changeState(EnemyStateTypes.TRACK, true);

        if (enemyController.tryWander(deltaTime))
        {
            enemyController.moveToTarget(deltaTime);
        }
        else stateMachine.changeState(EnemyStateTypes.IDLE, false);
    }

    public override void onUpdate(float deltaTime) { }

    void animPlay()
    {


    }

    public override void onExit() { }
}