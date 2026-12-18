using UnityEngine;

[CreateAssetMenu(fileName = "EffectState", menuName = "Game/Effect State")]
public class EffectState
{
    
    public string id;
    public string disPlayname;
    public bool isPositive = true;


    public virtual void onApply(LivingEntity target)
    {
        
    }

    public virtual void update(LivingEntity target)
    {
        
    }

    public virtual void onRemoved(LivingEntity target)
    {
        
    }

    public virtual void onExpired(LivingEntity target)
    {
        
    }
}