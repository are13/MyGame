
/// <summary>
/// 追击：重算路径（子类决定怎么算）+ 移动（子类决定怎么走）；进入攻击距离就切 ATTACK_POINT。
/// 目标丢失 → IDLE。
/// </summary>
public class EnemyTrack : EnemyStateBase
{

    public EnemyTrack(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        
    }

    public override void onFixedUpdate(float deltaTime)
    {
        //********changed********* 原来 Goblin.FixedUpdate / Fly.Update 的主体，现在由状态机在 FixedUpdate 里驱动
        if (!enemyController.hasTarget)
        {
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }

        enemyController.updatePath(deltaTime);
        enemyController.moveToTarget(deltaTime);

        //********changed********* 攻击决策从 moveToTarget 里提出来（以前 Goblin 是"路径走完才开打"，现在按 attackRange 判）
        if (enemyController.canBeginAttack()) stateMachine.changeState(EnemyStateTypes.ATTACK_POINT);
    }

    public override void onExit()
    {
        //********changed********* 这里不再 stopMove：Fly 要留着速度冲过玩家，有攻击动画的怪由 ATTACK_POINT.onEnter 停
    }
}
