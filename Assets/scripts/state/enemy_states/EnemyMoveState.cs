
/// <summary>
/// "会移动"的状态的公共父类：只管"走起来之后该播哪个朝向的行走动画"。
/// 具体往哪走、什么时候停、什么时候切状态，全部交给子类（TRACK / WANDER / 以后的逃跑、绕圈…）。
/// </summary>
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
