
/// <summary>
/// 游荡：走一个自己选的、静止的目标点。目标不会动，所以不需要每帧重算路径。
/// 看见玩家 → TRACK；到点 / 超时 / 卡住 → IDLE。
/// 行走动画由 EnemyMoveState 统一处理；"怎么走"由子类的 tryWander 负责（Goblin 走 A*，Fly 随机方向飞）。
/// </summary>
public class EnemyWander : EnemyMoveState
{

    public EnemyWander(enemy enemy) : base(enemy){}

    public override void onEnter()
    {
        resetDir();

        if (!enemyController.beginWander())
        {
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }

        animPlay();
    }

    public override void onFixedUpdate(float deltaTime)
    {
        if (enemyController.hasTarget)
        {
            stateMachine.changeState(EnemyStateTypes.TRACK);
            return;
        }

        if (!enemyController.tryWander(deltaTime)) stateMachine.changeState(EnemyStateTypes.IDLE);
    }

    public override void onExit() { }
}
