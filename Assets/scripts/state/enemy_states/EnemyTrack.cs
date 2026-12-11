
/// <summary>
/// 追击：重算路径（子类决定怎么算）+ 移动（子类决定怎么走）；进入攻击距离就切 ATTACK_POINT。
/// 目标丢失 → IDLE。
/// 行走动画：onEnter 播一次；方向变了才在 onUpdate 里补播（方向缓存放在这个状态自己身上）。
/// </summary>
public class EnemyTrack : EnemyStateBase
{

    WalkingDirState lastDir;
    bool hasDir;

    public EnemyTrack(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        hasDir = false;
        updateAnim();
    }

    public override void onFixedUpdate(float deltaTime)
    {
        if (!enemyController.hasTarget)
        {
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }

        enemyController.updatePath(deltaTime);
        enemyController.moveToTarget(deltaTime);

        if (enemyController.canBeginAttack()) stateMachine.changeState(EnemyStateTypes.ATTACK_POINT);
    }

    public override void onUpdate(float deltaTime)
    {
        updateAnim();
    }

    void updateAnim()
    {
        var dir = enemyController.getWalkingDir();

        if (hasDir && dir == lastDir) return;

        lastDir = dir;
        hasDir = true;

        enemyController.playAnimation(enemyController.getMoveAnim(dir));
    }

    public override void onExit()
    {
    }
}
