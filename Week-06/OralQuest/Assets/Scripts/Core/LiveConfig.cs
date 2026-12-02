using System;
using System.Globalization;
using UnityEngine;

/// <summary>
/// The live configuration file. Events may change content and looks only:
/// repetitions and detection thresholds belong to the therapist and stay out of it.
/// </summary>
[Serializable]
public class LiveConfig
{
    public int version;
    public LiveEvent[] events;

    /// <summary>Returns null when the text is not a usable configuration.</summary>
    public static LiveConfig Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            LiveConfig config = JsonUtility.FromJson<LiveConfig>(json);
            return config != null && config.version > 0 && config.events != null ? config : null;
        }
        catch (ArgumentException) { return null; }
    }

    public LiveEvent FindActive(DateTime utcNow)
    {
        foreach (LiveEvent liveEvent in events)
            if (liveEvent != null && liveEvent.IsActive(utcNow)) return liveEvent;
        return null;
    }
}

[Serializable]
public class LiveEvent
{
    public string id;
    public bool enabled;
    public string startUtc;
    public string endUtc;
    public string title;
    public string message;
    public string dustColor;
    public string backgroundColor;

    public bool IsActive(DateTime utcNow) =>
        enabled && TryDate(startUtc, out DateTime start) && TryDate(endUtc, out DateTime end) &&
        utcNow >= start && utcNow < end;

    private static bool TryDate(string value, out DateTime date) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out date);
}
