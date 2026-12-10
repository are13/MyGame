
/// <summary>
/// 待机：没人可追的时候停住，每隔 getSearchInterval() 秒找一次目标。
/// 找到目标 → TRACK。
/// </summary>
public class EnemyIdle : EnemyStateBase
{
    
    public EnemyIdle(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        enemyController.stopMove();
    }

    public override void onFixedUpdate(float deltaTime)
    {
        enemyController.searchTimer -= deltaTime;
        if (enemyController.searchTimer > 0f) return;

        enemyController.searchTimer = enemyController.getSearchInterval();
        enemyController.searchTarget();

        if (enemyController.hasTarget) stateMachine.changeState(EnemyStateTypes.TRACK);
    }

    public override void onExit()
    {
        
    }
}
