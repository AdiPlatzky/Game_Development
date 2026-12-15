using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>What was practiced on one day. Shown to the therapist; it is information, never a score.</summary>
[Serializable]
public class DayProgress
{
    public string date = "";
    public int visits;
    public int repetitions;
    public int holds;
}

/// <summary>The practice history, one record per day that had practice. Days without practice are not listed.</summary>
[Serializable]
public class ProgressLog
{
    public const int MaxDaysKept = 60;

    public List<DayProgress> days = new List<DayProgress>();

    public void AddVisit(DateTime now) => Today(now).visits++;
    public void AddRepetitions(DateTime now, int count) => Today(now).repetitions += Math.Max(0, count);
    public void AddHold(DateTime now) => Today(now).holds++;

    /// <summary>The newest days first, at most <paramref name="count"/>.</summary>
    public List<DayProgress> Latest(int count)
    {
        var result = new List<DayProgress>();
        for (int i = days.Count - 1; i >= 0 && result.Count < count; i--) result.Add(days[i]);
        return result;
    }

    private DayProgress Today(DateTime now)
    {
        string key = DailyVisitLog.DayKey(now);
        DayProgress last = days.Count > 0 ? days[days.Count - 1] : null;
        if (last != null && last.date == key) return last;

        var record = new DayProgress { date = key };
        days.Add(record);
        while (days.Count > MaxDaysKept) days.RemoveAt(0);
        return record;
    }

    public string ToJson() => JsonUtility.ToJson(this);

    /// <summary>Returns an empty log when the text is missing or damaged.</summary>
    public static ProgressLog Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new ProgressLog();
        try
        {
            ProgressLog log = JsonUtility.FromJson<ProgressLog>(json) ?? new ProgressLog();
            log.days ??= new List<DayProgress>();
            return log;
        }
        catch (ArgumentException)
        {
            return new ProgressLog();
        }
    }
}
