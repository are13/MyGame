
public abstract class EnemyStateBase : IState
{

    protected enemy enemyController;
    public EnemyStateBase(enemy enemy) => enemyController = enemy;
    
    public virtual void onEnter()
    {
        
    }

    public virtual void onUpdate(float deltaTime)
    {
        

    }

    public virtual void onExit()
    {
        
    }

    
}