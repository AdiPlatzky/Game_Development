using System;
using System.Globalization;
using UnityEngine;

/// <summary>
/// How many visits were finished on one calendar day (local time). When the day changes the count
/// simply starts again from zero: nothing is lost, nothing is counted against the player.
/// </summary>
[Serializable]
public class DailyVisitLog
{
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>The local date of the last recorded visit, written as yyyy-MM-dd. Empty when nothing was recorded.</summary>
    public string date = "";
    public int visits;

    /// <summary>The date text used for the given moment, always in the same format regardless of the device language.</summary>
    public static string DayKey(DateTime moment) => moment.ToString(DateFormat, CultureInfo.InvariantCulture);

    /// <summary>Visits finished on the day of "now". Zero when the stored day is a different day.</summary>
    public int VisitsToday(DateTime now)
    {
        return date == DayKey(now) ? Math.Max(0, visits) : 0;
    }

    /// <summary>Records one finished visit and returns the number of visits finished today.</summary>
    public int AddVisit(DateTime now)
    {
        string today = DayKey(now);
        if (date != today)
        {
            date = today;
            visits = 0;
        }
        if (visits < int.MaxValue) visits++;
        return visits;
    }

    public string ToJson() => JsonUtility.ToJson(this);

    /// <summary>Returns an empty log when the text is missing or damaged.</summary>
    public static DailyVisitLog Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new DailyVisitLog();
        try
        {
            DailyVisitLog log = JsonUtility.FromJson<DailyVisitLog>(json);
            if (log == null || log.visits < 0) return new DailyVisitLog();
            if (log.date == null) log.date = "";
            return log;
        }
        catch (ArgumentException)
        {
            return new DailyVisitLog();
        }
    }
}
