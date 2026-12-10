
using System.Collections.Generic;

public class EnemyStateMachine
{
    
    private readonly Dictionary<EnemyStateTypes,IState> states = new();
    IState currentState;

    public EnemyStateTypes currentType;
}