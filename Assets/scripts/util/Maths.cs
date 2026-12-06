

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
    public static UnityEngine.Vector2 getDirection(float degree)
    {

        float rad = degree * Mathf.Deg2Rad;
        return new UnityEngine.Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
    public static float[] getSpreadAngles(float baseAngle, int count, float spread)
    {

        if (count <= 0) return System.Array.Empty<float>();

        var result = new float[count];
        float start = -spread * (count - 1) * 0.5f;

        for (int i = 0; i < count; i++) result[i] = baseAngle + start + spread * i;

        return result;
    }
}