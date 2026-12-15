using UnityEngine;

/// <summary>Small easing functions for animations. Pure maths, so they are unit tested.</summary>
public static class Easing
{
    /// <summary>
    /// Starts fast, overshoots a little and settles: a bouncy "pop" for growing plants.
    /// Returns 0 at t = 0 and 1 at t = 1. A larger overshoot amount gives a bigger bounce.
    /// </summary>
    public static float OutBack(float t, float overshootAmount)
    {
        float shifted = Mathf.Clamp01(t) - 1f;
        return 1f + (overshootAmount + 1f) * shifted * shifted * shifted + overshootAmount * shifted * shifted;
    }
}
