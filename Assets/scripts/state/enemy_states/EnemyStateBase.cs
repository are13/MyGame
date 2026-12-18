
public abstract class EnemyStateBase : IState
{

    protected enemy enemyController;

    protected EnemyStateMachine stateMachine => enemyController.stateMachine;

    public EnemyStateBase(enemy enemy) => enemyController = enemy;

    public virtual void onEnter()
    {
        
    }
    public virtual void onFixedUpdate(float deltaTime)
    {
        
    }

    public virtual void onUpdate(float deltaTime)
    {
        

    }

    public virtual void onExit()
    {
        
    }

    
}
