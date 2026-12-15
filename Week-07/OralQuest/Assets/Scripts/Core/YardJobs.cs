using System;
using System.Collections.Generic;

/// <summary>A place in the yard the patient can choose to work at. New places go at the end.</summary>
public enum YardArea
{
    Bed,
    Trees,
    Path,
    Corner,
    RightTree,
    LeftTree,
    Duck,
    Bird,
}

/// <summary>One thing that can be done at one place.</summary>
[Serializable]
public struct YardJob
{
    public YardArea area;
    /// <summary>Which bed, when <see cref="area"/> is <see cref="YardArea.Bed"/>.</summary>
    public int plot;
    public GardeningStage stage;
    /// <summary>True when the place is waiting for care; false when it is only something one may like to do.</summary>
    public bool needed;

    /// <summary>The same for two jobs at the same place.</summary>
    public string Place => area == YardArea.Bed ? area + " " + plot : area.ToString();
}

/// <summary>
/// What the patient can choose from. The therapist decides which jobs take part and how many exercises
/// make a visit; the patient decides which of them, and in what order. In one visit no movement comes
/// twice and every place is worked once, so a bed moves at most one step. Choosing a seed is not an
/// exercise and is not counted. Decorating is a gift after the exercises, once a day.
/// </summary>
public static class YardJobs
{
    /// <param name="today">The day key, see <see cref="DailyVisitLog.DayKey"/>.</param>
    public static List<YardJob> Offered(YardSave yard, TherapistSettings settings, string today)
    {
        var jobs = new List<YardJob>();
        if (yard == null || settings == null) return jobs;
        if (Done(yard) < Wanted(settings)) jobs = Open(yard, settings);
        if (jobs.Count > 0) return jobs;

        if (Done(yard) > 0 && settings.IsEnabled(GardeningStage.Design) && yard.decoratedDay != today &&
            !yard.visitWorked.Contains(YardArea.Corner.ToString()))
            jobs.Add(new YardJob { area = YardArea.Corner, stage = GardeningStage.Design });
        return jobs;
    }

    /// <summary>How many exercises this visit holds: what was asked, or less when fewer can be done.</summary>
    public static int PerVisit(YardSave yard, TherapistSettings settings)
    {
        if (yard == null || settings == null) return 0;
        var movements = new HashSet<StageMovement>();
        foreach (YardJob job in Open(yard, settings))
        {
            StageMovement movement = GardeningStageCatalog.MovementOf(job.stage);
            if (movement != StageMovement.Choice) movements.Add(movement);
        }
        return Math.Min(Wanted(settings), Done(yard) + movements.Count);
    }

    /// <summary>How many exercises of this visit are behind.</summary>
    public static int Done(YardSave yard)
    {
        int count = 0;
        foreach (GardeningStage stage in yard.visitStages)
            if (GardeningStageCatalog.MovementOf(stage) != StageMovement.Choice) count++;
        return count;
    }

    private static int Wanted(TherapistSettings settings) =>
        Math.Max(TherapistSettings.MinStagesPerVisit, settings.stagesPerVisit);

    /// <summary>The jobs whose place was not worked yet and whose movement did not come yet.</summary>
    private static List<YardJob> Open(YardSave yard, TherapistSettings settings)
    {
        var used = new HashSet<StageMovement>();
        foreach (GardeningStage stage in yard.visitStages) used.Add(GardeningStageCatalog.MovementOf(stage));
        used.Remove(StageMovement.Choice);
        var jobs = new List<YardJob>();

        for (int i = 0; i < yard.plots.Count; i++)
        {
            GardeningStage? next = yard.plots[i].NextBedStage(settings);
            // A finished bed can still be watered.
            if (next.HasValue) Add(new YardJob { area = YardArea.Bed, plot = i, stage = next.Value, needed = true });
            else if (yard.plots[i].IsFinished && settings.IsEnabled(GardeningStage.Water))
                Add(new YardJob { area = YardArea.Bed, plot = i, stage = GardeningStage.Water });
        }
        Place(YardArea.Trees, GardeningStage.Prune);
        Place(YardArea.RightTree, GardeningStage.TreeRight);
        Place(YardArea.LeftTree, GardeningStage.TreeLeft);
        Place(YardArea.Path, GardeningStage.Sweep);
        Place(YardArea.Duck, GardeningStage.FeedDuck);
        Place(YardArea.Bird, GardeningStage.Whistle);
        return jobs;

        void Place(YardArea area, GardeningStage stage)
        {
            if (settings.IsEnabled(stage)) Add(new YardJob { area = area, stage = stage, needed = true });
        }

        void Add(YardJob job)
        {
            if (!yard.visitWorked.Contains(job.Place) &&
                !used.Contains(GardeningStageCatalog.MovementOf(job.stage))) jobs.Add(job);
        }
    }
}
