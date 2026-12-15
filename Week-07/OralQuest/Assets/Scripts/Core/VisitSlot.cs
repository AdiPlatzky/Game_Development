using System;

/// <summary>
/// One visit is offered in every part of the day (morning, noon, evening). There is no countdown: the next
/// one is simply there when the light changes, and a skipped one costs nothing.
/// </summary>
public static class VisitSlot
{
    private static readonly DailyRhythm Rhythm = new DailyRhythm();

    public static string Key(DateTime moment) => DailyVisitLog.DayKey(moment) + " " + Rhythm.GetTimeOfDay(moment);

    /// <summary>The Hebrew words for when the next visit opens.</summary>
    public static string NextText(DateTime moment)
    {
        switch (Rhythm.GetTimeOfDay(moment))
        {
            case TimeOfDay.Morning: return "בצהריים";
            case TimeOfDay.Noon: return "בערב";
            default: return "מחר בבוקר";
        }
    }
}
