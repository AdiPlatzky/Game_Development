using System;

/// <summary>
/// One bed the patient tends. It remembers how far it got through the gardening steps, so the next
/// visit continues where this one stopped. Nothing ever goes back or withers.
/// </summary>
[Serializable]
public class GardenPlot
{
    /// <summary>The steps that happen on a bed, in order: from preparing the soil until the plants grow.</summary>
    public static readonly GardeningStage[] Steps =
    {
        GardeningStage.Soil, GardeningStage.Holes, GardeningStage.Sow, GardeningStage.Firm,
        GardeningStage.Water, GardeningStage.Grow,
    };

    public static int StageCount => Steps.Length;

    /// <summary>The kind of bed the patient chose (for example "lettuce", "flowers", "pots"). Empty = not chosen.</summary>
    public string bedType = "";
    /// <summary>How many steps of the order are behind this bed, from 0 to <see cref="StageCount"/>.</summary>
    public int stagesDone;

    public bool IsFinished => stagesDone >= StageCount;

    /// <summary>The next step of this bed that the therapist left on; null when none is left.</summary>
    public GardeningStage? NextBedStage(TherapistSettings settings)
    {
        if (settings == null) return null;
        for (int i = Math.Max(0, stagesDone); i < StageCount; i++)
        {
            if (settings.IsEnabled(Steps[i])) return Steps[i];
        }
        return null;
    }

    /// <summary>
    /// Records that a step was done on this bed. Steps never move the bed backwards, and work
    /// elsewhere in the yard (trees, path, decorating) does not move it.
    /// </summary>
    public void Complete(GardeningStage stage)
    {
        int step = Array.IndexOf(Steps, stage);
        if (step >= 0) stagesDone = Math.Max(stagesDone, step + 1);
    }
}
