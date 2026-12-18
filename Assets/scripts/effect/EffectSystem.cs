
using System.Collections.Generic;

public class EffectSystem
{

    LivingEntity owner;
    List<EffectInstance> instances = new();

    public EffectSystem(LivingEntity livingEntity)
    {

        owner = livingEntity;
    }

    public void applyEffect(EffectState state, float duration) => applyEffect(new EffectInstance(state, duration));

    public void applyEffect(EffectInstance effectInstance)
    {
        if (effectInstance != null)
        {
            instances.Add(effectInstance);
            if (effectInstance.level >= 1)
            {
                effectInstance.state.onApply(owner);
            }
        }
    }

    public void tick(float deltaTime)
    {
        foreach (var instance in instances)
        {
            instance.left -= deltaTime;
            instance.state.update(owner);
        }

        expires();
    }

    public void removeEffect(EffectState state)
    {
        
        for (int i = 0; i < instances.Count; i++)
        {
            if (instances[i].state == state)
            {
                instances[i].state.onRemoved(owner);
                instances.RemoveAt(i);
            }
        }
    }

    void expires()
    {
        for (int i = instances.Count - 1; i >= 0; i--)
        {
            if (instances[i].left <= 0)
            {

                instances[i].state.onExpired(owner);
                instances.RemoveAt(i);
            }
        }
    }
}