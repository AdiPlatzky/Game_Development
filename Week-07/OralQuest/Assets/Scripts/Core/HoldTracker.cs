using System;

/// <summary>
/// A filling bar for "hold this pose". While the value is at or above the threshold the bar fills;
/// otherwise it pauses and slowly drains back toward empty. There is no failure state and no countdown.
/// </summary>
public class HoldTracker
{
    public const float DefaultDrainPerSecond = 0.15f;
    public const float MinRequiredSeconds = 0.1f;

    private readonly float threshold;
    private float requiredSeconds;
    private float drainPerSecond = DefaultDrainPerSecond;

    /// <summary>Fill amount from 0 to 1.</summary>
    public float Progress { get; private set; }

    public bool Completed { get; private set; }

    /// <summary>Seconds of holding that fill the bar. At least MinRequiredSeconds.</summary>
    public float RequiredSeconds
    {
        get => requiredSeconds;
        set => requiredSeconds = Math.Max(MinRequiredSeconds, value);
    }

    /// <summary>How much of the bar (0 to 1) drains each second while not holding. Never negative.</summary>
    public float DrainPerSecond
    {
        get => drainPerSecond;
        set => drainPerSecond = Math.Max(0f, value);
    }

    public HoldTracker(float threshold, float requiredSeconds)
    {
        this.threshold = threshold;
        RequiredSeconds = requiredSeconds;
    }

    /// <summary>Feeds one measurement. Returns true exactly once, when the bar becomes full.</summary>
    public bool Feed(bool hasFace, float value, float deltaSeconds)
    {
        if (Completed || !(deltaSeconds > 0f)) return false;

        bool holding = hasFace && value >= threshold;
        if (holding)
        {
            Progress = Math.Min(1f, Progress + deltaSeconds / requiredSeconds);
            if (Progress >= 1f)
            {
                Completed = true;
                return true;
            }
        }
        else
        {
            Progress = Math.Max(0f, Progress - drainPerSecond * deltaSeconds);
        }
        return false;
    }

    public void Reset()
    {
        Progress = 0f;
        Completed = false;
    }
}
