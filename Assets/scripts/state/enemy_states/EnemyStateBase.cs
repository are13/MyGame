
public abstract class EnemyStateBase : IState
{

    protected enemy enemyController;

    //********changed********* 状态里改状态统一走这个，不用每次 enemyController.stateMachine
    protected EnemyStateMachine stateMachine => enemyController.stateMachine;

    public EnemyStateBase(enemy enemy) => enemyController = enemy;

    public virtual void onEnter()
    {
        
    }

    //********changed********* 逻辑层（enemy.FixedUpdate 驱动），跑在固定时间步上
    public virtual void onFixedUpdate(float deltaTime)
    {
        
    }

    //********changed********* 表现层（enemy.Update 驱动），每渲染帧一次
    public virtual void onUpdate(float deltaTime)
    {
        

    }

    public virtual void onExit()
    {
        
    }

    
}
