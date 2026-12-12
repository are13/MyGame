
/// <summary>
/// 追击：追一个会动的目标（玩家），所以每 pathFindGap 秒要重算一次路径。
/// 进入攻击距离就切 ATTACK_POINT；目标丢失 → IDLE。
/// 行走动画由 EnemyMoveState 统一处理（onEnter 播一次，方向变了才补播）。
/// </summary>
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

        enemyController.moveToTarget(deltaTime);

        if (enemyController.canBeginAttack()) stateMachine.changeState(EnemyStateTypes.ATTACK_POINT);
    }

    public override void onExit()
    {
    }
}
