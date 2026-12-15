using UnityEngine;

/// <summary>Saves the garden memory on this device (PlayerPrefs). Nothing leaves the device.</summary>
public static class GardenMemoryStore
{
    private const string Key = "oralquest.garden";

    public static GardenMemory Load() => GardenMemory.Parse(PlayerPrefs.GetString(Key, ""));

    public static void Save(GardenMemory memory)
    {
        PlayerPrefs.SetString(Key, memory.ToJson());
        PlayerPrefs.Save();
    }
}
