

using System.Numerics;
using UnityEngine;

public static class Maths
{
    
    public static float getAngleFromTo(UnityEngine.Vector2 from, UnityEngine.Vector2 to)
    {
        
        var temp = to - from;
        return getAngleRelated(temp);
    }

    public static float getAngleRelated(UnityEngine.Vector2 related)
    {
        
        return Mathf.Rad2Deg * Mathf.Atan2(related.y, related.x);
    }
}