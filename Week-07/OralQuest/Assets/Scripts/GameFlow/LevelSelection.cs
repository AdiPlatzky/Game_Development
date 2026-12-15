using UnityEngine;

/// <summary>
/// Carries the level chosen in the menu to the game scene. It is a plain object that lives
/// until the game scene has read it; it is not a singleton (the loader finds it by type).
/// </summary>
public class LevelSelection : MonoBehaviour
{
    public int Index { get; private set; }

    public static LevelSelection Create(int index)
    {
        foreach (LevelSelection old in FindObjectsByType<LevelSelection>(FindObjectsInactive.Include))
            DestroyImmediate(old.gameObject);

        var carrier = new GameObject("LevelSelection");
        DontDestroyOnLoad(carrier);
        var selection = carrier.AddComponent<LevelSelection>();
        selection.Index = index;
        return selection;
    }
}
