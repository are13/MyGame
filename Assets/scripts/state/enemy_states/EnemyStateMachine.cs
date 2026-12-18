
using System.Collections.Generic;
using UnityEngine;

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

    public void changeState(EnemyStateTypes targetType, bool isForced = false)
    {

        if (!states.TryGetValue(targetType, out var next))
        {
            Debug.LogError($"EnemyStateMachine: {targetType} did not register!");
            return;
        }

        if (currentState != null)
        {
            if (currentType == targetType) return;

            if (currentType == EnemyStateTypes.DIE && !isForced) return;
        }

        if (currentType == EnemyStateTypes.ATTACK || currentType == EnemyStateTypes.ATTACK_POINT)
        {

            UnityEngine.Debug.Log(
            $"[FSM] {currentType} -> {targetType}\n" +
            $"Frame: {Time.frameCount}\n" +
            $"Call Stack:\n{System.Environment.StackTrace}"
        );
        }

        currentState?.onExit();
        currentState = next;
        currentType = targetType;
        next.onEnter();
    }

    public void FixedUpdate(float deltaTime)
    {
        if (currentState != null) currentState.onFixedUpdate(deltaTime);
    }
    public void Update(float deltaTime)
    {
        if (currentState != null) currentState.onUpdate(deltaTime);
    }
}
