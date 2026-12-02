using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Remembers the last few visits on this device (PlayerPrefs). No personal data is stored.</summary>
public static class VisitHistoryStore
{
    private const string Key = "oralquest.visits";

    [Serializable]
    private class Wrapper { public VisitRecord[] visits = Array.Empty<VisitRecord>(); }

    public static List<VisitRecord> Load()
    {
        try
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json)) return new List<VisitRecord>();
            Wrapper wrapper = JsonUtility.FromJson<Wrapper>(json);
            return wrapper?.visits != null ? new List<VisitRecord>(wrapper.visits) : new List<VisitRecord>();
        }
        catch (ArgumentException)
        {
            return new List<VisitRecord>();
        }
    }

    /// <summary>Adds a visit and keeps only the latest "keepLast" ones.</summary>
    public static List<VisitRecord> Add(VisitRecord visit, int keepLast)
    {
        List<VisitRecord> visits = Load();
        visits.Add(visit);
        if (visits.Count > keepLast) visits.RemoveRange(0, visits.Count - keepLast);

        PlayerPrefs.SetString(Key, JsonUtility.ToJson(new Wrapper { visits = visits.ToArray() }));
        PlayerPrefs.Save();
        return visits;
    }
}
