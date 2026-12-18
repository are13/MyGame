public class EffectInstance
{

    public EffectState state;
    public float left;
    public float level;

    public EffectInstance(EffectState state, float totalDuration = 30f, int level = 1)
    {
        this.state = state;
        left = totalDuration;
        this.level = level;
    }
}