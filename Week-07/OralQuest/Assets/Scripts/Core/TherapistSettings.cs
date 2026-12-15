using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the therapist decided: which gardening steps take part, how many repetitions, how long to hold,
/// and how many steps make one visit. These numbers never depend on a game level.
/// </summary>
[Serializable]
public class TherapistSettings
{
    public const int MinRepetitions = 1;
    public const int MaxRepetitions = 30;
    public const float MinHoldSeconds = 1f;
    public const float MaxHoldSeconds = 15f;
    public const int MinStagesPerVisit = 1;
    public const int DefaultStagesPerVisit = 4;

    public int repetitions = LevelDefaults.TherapistRepetitions;
    public float holdSeconds = ChoreCatalog.DefaultHoldSeconds;
    public int stagesPerVisit = DefaultStagesPerVisit;
    /// <summary>Steps the therapist switched off. Sowing cannot be switched off: a bed cannot grow without it.</summary>
    public List<GardeningStage> disabledStages = new List<GardeningStage>();

    public bool IsEnabled(GardeningStage stage) =>
        stage == GardeningStage.Sow || !disabledStages.Contains(stage);

    public void SetEnabled(GardeningStage stage, bool enabled)
    {
        if (enabled) disabledStages.Remove(stage);
        else if (stage != GardeningStage.Sow && !disabledStages.Contains(stage))
            disabledStages.Add(stage);
    }

    /// <summary>Brings damaged or out-of-range values back inside the allowed range.</summary>
    public TherapistSettings Clamp()
    {
        repetitions = Mathf.Clamp(repetitions, MinRepetitions, MaxRepetitions);
        holdSeconds = float.IsNaN(holdSeconds) ? ChoreCatalog.DefaultHoldSeconds
            : Mathf.Clamp(holdSeconds, MinHoldSeconds, MaxHoldSeconds);
        stagesPerVisit = Math.Max(MinStagesPerVisit, stagesPerVisit);
        disabledStages ??= new List<GardeningStage>();
        return this;
    }

    public string ToJson() => JsonUtility.ToJson(this);

    /// <summary>Returns the defaults when the text is missing or damaged.</summary>
    public static TherapistSettings Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new TherapistSettings();
        try
        {
            return (JsonUtility.FromJson<TherapistSettings>(json) ?? new TherapistSettings()).Clamp();
        }
        catch (ArgumentException)
        {
            return new TherapistSettings();
        }
    }
}
