
/// <summary>
/// 待机：没人可追的时候停住，每隔 getSearchInterval() 秒找一次目标。
/// 找到目标 → TRACK。动画由状态自己 Play（Goblin: idle，Fly: fly）。
/// </summary>
public class EnemyIdle : EnemyStateBase
{
    
    public EnemyIdle(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        enemyController.stopMove();
        // enemyController.updateWalkAnimation();
    }

    public override void onFixedUpdate(float deltaTime)
    {
        enemyController.searchTimer -= deltaTime;
        if (enemyController.searchTimer > 0f) return;

        enemyController.searchTimer = enemyController.getSearchInterval();
        enemyController.searchTarget();

        if (enemyController.hasTarget) stateMachine.changeState(EnemyStateTypes.TRACK);
    }

    public override void onUpdate(float deltaTime)
    {
        // enemyController.updateWalkAnimation();
    }

    public override void onExit()
    {
        
    }
}
