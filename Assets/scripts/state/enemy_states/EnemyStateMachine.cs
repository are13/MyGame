
using System.Collections.Generic;

public class EnemyStateMachine
{

    private readonly Dictionary<EnemyStateTypes, EnemyStateBase> states = new();
    EnemyStateBase currentState;

    public EnemyStateTypes currentType { get; private set; }

    public bool IsDead => currentType == EnemyStateTypes.DIE;

    public void register(EnemyStateTypes state, EnemyStateBase enemyState)
    {
        states[state] = enemyState;
    }

    public void changeState(EnemyStateTypes targetType, bool isForced=false)
    {

        if (IsDead && targetType != EnemyStateTypes.DIE) return;   // 死亡是终态
        if (!isForced && currentState != null && currentType == targetType) return;

        currentState?.onExit();
        currentType = targetType;
        currentState = states[targetType];
        currentState.onEnter();
    }

    public void FixedUpdate(float deltaTime)
    {
        
        currentState.onUpdate(deltaTime);
    }
}