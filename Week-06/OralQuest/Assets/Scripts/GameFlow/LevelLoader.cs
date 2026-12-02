using System;
using UnityEngine;

/// <summary>
/// Reads the selected level and applies its map and parameters to the scene.
/// It runs before the other scripts' Start so the map is ready when the leaves spawn.
/// </summary>
[DefaultExecutionOrder(-100)]
public class LevelLoader : MonoBehaviour
{
    [SerializeField] private LevelCatalog catalog;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private Transform decorationsRoot;
    [Tooltip("Level used when the scene is played directly in the editor.")]
    [SerializeField, Min(0)] private int defaultLevelIndex;

    public LevelDefinition Current { get; private set; }
    public int CurrentIndex { get; private set; }
    public LevelCatalog Catalog => catalog;

    /// <summary>Raised once, after the level has been applied.</summary>
    public event Action<LevelDefinition> LevelStarted;

    private void Start()
    {
        if (catalog == null || catalog.levels.Count == 0 || spawner == null)
        {
            Debug.LogError("LevelLoader needs a catalog with levels and a DustSpawner.", this);
            enabled = false;
            return;
        }

        LevelSelection selection = FindFirstObjectByType<LevelSelection>();
        int wanted = selection != null ? selection.Index : defaultLevelIndex;
        CurrentIndex = Mathf.Clamp(wanted, 0, catalog.levels.Count - 1);
        Current = catalog.levels[CurrentIndex];

        spawner.Configure(Current.leafPositions);
        ShowDecorations(Current.decorations);
        Debug.Log($"Level started: {Current.title}");
        LevelStarted?.Invoke(Current);
    }

    private void ShowDecorations(int count)
    {
        if (decorationsRoot == null) return;
        for (int i = 0; i < decorationsRoot.childCount; i++)
            decorationsRoot.GetChild(i).gameObject.SetActive(i < count);
    }
}
