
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

    public void changeState(EnemyStateTypes targetType, bool isForced=false)
    {

        //********changed********* 没注册的状态直接报错返回，别让后面 currentState.onEnter() 变成 NRE
        if (!states.TryGetValue(targetType, out var next))
        {
            Debug.LogError($"EnemyStateMachine: {targetType} 没有注册");
            return;
        }

        if (currentState != null)
        {
            //********changed********* 同一状态不重入：死亡动画事件触发多次时，DIE.onEnter 也只会跑一次（不会重复掉落）
            if (currentType == targetType) return;

            //********changed********* 死亡是终态，只有 isForced（onSpawn 重生）能离开
            if (currentType == EnemyStateTypes.DIE && !isForced) return;
        }

        currentState?.onExit();
        currentState = next;
        currentType = targetType;
        next.onEnter();
    }

    //********changed********* 逻辑层：在 enemy.FixedUpdate 里用 Time.fixedDeltaTime 调
    public void FixedUpdate(float deltaTime)
    {
        if (currentState != null) currentState.onFixedUpdate(deltaTime);
    }

    //********changed********* 表现层：在 enemy.Update 里用 Time.deltaTime 调
    public void Update(float deltaTime)
    {
        if (currentState != null) currentState.onUpdate(deltaTime);
    }
}
