using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 能量系统（能量 / 灵力）：负责存当前值、上限、消耗、回复。
/// 纯 C# 类，不继承 MonoBehaviour —— 由持有者（Player）在 FixedUpdate 里驱动 update()。
/// UI 需要的话监听 onPowerChanged(current, max) 即可，本类不关心表现层。
/// </summary>
public class PowerSystem
{
    //********changed********* 数值变化回调：(current, max)，UI 未接入时是空的，不影响逻辑
    public UnityEvent<float, float> onPowerChanged = new UnityEvent<float, float>();

    public float max { get; private set; } = 0f;
    public float current { get; private set; } = 0f;

    //********changed********* 回复：最后一次消耗后等 regenDelay 秒，再按 regenPerSecond 每秒回复
    public float regenPerSecond = 20f;
    public float regenDelay = 0.8f;

    float regenTimer;

    public float ratio => max > 0f ? Mathf.Clamp01(current / max) : 0f;
    public bool isFull => current >= max;

    /// <summary>初始化成满能量。regenPerSecond / regenDelay 传负数表示不覆盖默认值。</summary>
    public void init(float max, float regenPerSecond = -1f, float regenDelay = -1f)
    {
        this.max = Mathf.Max(0f, max);
        current = this.max;

        if (regenPerSecond >= 0f) this.regenPerSecond = regenPerSecond;
        if (regenDelay >= 0f) this.regenDelay = regenDelay;

        regenTimer = 0f;
        notify();
    }

    /// <summary>改上限（例如升级/吃药），当前值不涨、只被截断。</summary>
    public void setMax(float newMax)
    {
        max = Mathf.Max(0f, newMax);
        current = Mathf.Min(current, max);
        notify();
    }

    //********changed********* 先查后扣：调用方可以一次判完再决定要不要扣（避免扣一半要回滚）
    public bool has(float cost) => cost <= 0f || current >= cost;

    /// <summary>够就扣并返回 true；不够返回 false 且数值不动。</summary>
    public bool tryConsume(float cost)
    {
        if (cost > 0f && current < cost) return false;

        if (cost > 0f)
        {
            current = Mathf.Max(0f, current - cost);
            regenTimer = regenDelay;
            notify();
        }

        return true;
    }

    /// <summary>外部补能量（吃药/拾取），会被上限截断。</summary>
    public void restore(float amount)
    {
        if (amount <= 0f || current >= max) return;

        current = Mathf.Min(max, current + amount);
        notify();
    }

    public void refill()
    {
        if (current >= max) return;

        current = max;
        regenTimer = 0f;
        notify();
    }

    /// <summary>每帧驱动回复。主动调用者决定冻结时要不要调（Player 冻结时直接 return，就不调）。</summary>
    public void update(float deltaTime)
    {
        if (current >= max)
        {
            regenTimer = 0f;
            return;
        }

        if (regenTimer > 0f)
        {
            regenTimer -= deltaTime;
            return;
        }

        if (regenPerSecond <= 0f) return;

        current = Mathf.Min(max, current + regenPerSecond * deltaTime);
        notify();
    }

    void notify() => onPowerChanged?.Invoke(current, max);
}
