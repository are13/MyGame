using UnityEngine;
using UnityEngine.Events;

public class PowerSystem
{
    public UnityEvent<float, float> onPowerChanged = new UnityEvent<float, float>();

    public float max { get; private set; } = 0f;
    public float current { get; private set; } = 0f;
    public float regenPerSecond = 5f;
    public float regenDelay = 2f;

    float regenTimer;

    public float ratio => max > 0f ? Mathf.Clamp01(current / max) : 0f;
    public bool isFull => current >= max;

    public void init(float max, float regenPerSecond = -1f, float regenDelay = -1f)
    {
        this.max = Mathf.Max(0f, max);
        current = this.max;

        if (regenPerSecond >= 0f) this.regenPerSecond = regenPerSecond;
        if (regenDelay >= 0f) this.regenDelay = regenDelay;

        regenTimer = 0f;
        notify();
    }

    public void setMax(float newMax)
    {
        max = Mathf.Max(0f, newMax);
        current = Mathf.Min(current, max);
        notify();
    }

    public bool has(float cost) => cost <= 0f || current >= cost;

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
