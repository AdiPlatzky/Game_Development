using System;

/// <summary>
/// The numbers the patient sees at the top of the yard. Practice days are counted in total, not as a
/// streak, so a missed day never takes anything away.
/// </summary>
public static class YardStats
{
    public const int VisitsPerDay = 3;

    public static int PracticeDays(ProgressLog log)
    {
        if (log == null) return 0;
        int count = 0;
        foreach (DayProgress day in log.days)
            if (day.visits > 0 || day.repetitions > 0 || day.holds > 0) count++;
        return count;
    }

    /// <summary>Visits already made today. An extra visit opened by the therapist does not pass the maximum.</summary>
    public static int VisitsToday(ProgressLog log, DateTime now)
    {
        if (log == null) return 0;
        string today = DailyVisitLog.DayKey(now);
        foreach (DayProgress day in log.days)
            if (day.date == today) return Math.Min(VisitsPerDay, day.visits);
        return 0;
    }
}
