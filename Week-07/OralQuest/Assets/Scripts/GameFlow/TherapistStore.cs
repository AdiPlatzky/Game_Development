using UnityEngine;

/// <summary>Keeps the therapist's settings and the practice history on this device (PlayerPrefs).</summary>
public static class TherapistStore
{
    private const string SettingsKey = "oralquest.therapist";
    private const string ProgressKey = "oralquest.progress";

    /// <summary>The saved settings, or the defaults when nothing valid was saved.</summary>
    public static TherapistSettings LoadSettings() => TherapistSettings.Parse(PlayerPrefs.GetString(SettingsKey, ""));

    public static void SaveSettings(TherapistSettings settings) => Save(SettingsKey, settings.ToJson());

    /// <summary>The saved history, or an empty one.</summary>
    public static ProgressLog LoadProgress() => ProgressLog.Parse(PlayerPrefs.GetString(ProgressKey, ""));

    public static void SaveProgress(ProgressLog log) => Save(ProgressKey, log.ToJson());

    private static void Save(string key, string json)
    {
        PlayerPrefs.SetString(key, json);
        PlayerPrefs.Save();
    }
}
