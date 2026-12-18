
public abstract class EnemyMoveState : EnemyStateBase
{

    WalkingDirState lastDir;
    bool hasDir;

    protected EnemyMoveState(enemy enemy) : base(enemy){}
    protected void resetDir() => hasDir = false;
    protected void animPlay()
    {
        var dir = enemyController.getWalkingDir();

        if (hasDir && dir == lastDir) return;

        lastDir = dir;
        hasDir = true;

        enemyController.playAnimation(enemyController.getMoveAnim(dir));
    }
    public override void onUpdate(float deltaTime) => animPlay();
}
