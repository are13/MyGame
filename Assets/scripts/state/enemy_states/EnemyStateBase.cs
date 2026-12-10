
public abstract class EnemyStateBase : IState
{

    protected EnemyStateController enemyController;
    public EnemyStateBase(EnemyStateController enemy) => enemyController = enemy;
    
    public virtual void onEnter()
    {
        
    }

    public virtual void onUpdate()
    {
        

    }

    public virtual void onExit()
    {
        
    }

    
}