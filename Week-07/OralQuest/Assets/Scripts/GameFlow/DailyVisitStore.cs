using System;
using UnityEngine;

/// <summary>
/// Remembers how many visits were finished today on this device (PlayerPrefs).
/// The time is passed in, so the store can be tested with any date.
/// </summary>
public static class DailyVisitStore
{
    private const string Key = "oralquest.dailyvisits";

    public static DailyVisitLog Load() => DailyVisitLog.Parse(PlayerPrefs.GetString(Key, ""));

    public static int VisitsToday(DateTime now) => Load().VisitsToday(now);

    /// <summary>Records a finished visit and returns the number of visits finished today.</summary>
    public static int AddVisit(DateTime now)
    {
        DailyVisitLog log = Load();
        int today = log.AddVisit(now);
        PlayerPrefs.SetString(Key, log.ToJson());
        PlayerPrefs.Save();
        return today;
    }
}
