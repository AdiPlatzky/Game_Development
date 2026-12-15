using UnityEngine;

/// <summary>Keeps the patient's yard on this device (PlayerPrefs).</summary>
public static class YardStore
{
    private const string Key = "oralquest.yard";

    public static YardSave Load() => YardSave.Parse(PlayerPrefs.GetString(Key, ""));

    public static void Save(YardSave save)
    {
        PlayerPrefs.SetString(Key, save.ToJson());
        PlayerPrefs.Save();
    }
}
