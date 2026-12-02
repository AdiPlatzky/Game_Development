using UnityEngine;

/// <summary>Shows how many leaf piles are cleared, for example "3 מתוך 5".</summary>
public class ProgressView : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private HebrewLabel label;
    [SerializeField, Tooltip("{0} = done, {1} = total.")]
    private string format = "{0} מתוך {1}";

    private void OnEnable()
    {
        levelLoader.LevelStarted += OnLevelStarted;
        spawner.LeafCleared += OnLeafCleared;
    }

    private void OnDisable()
    {
        levelLoader.LevelStarted -= OnLevelStarted;
        spawner.LeafCleared -= OnLeafCleared;
    }

    private void OnLevelStarted(LevelDefinition level) => Refresh(0, level.leafPositions.Length);

    private void OnLeafCleared(int index, Vector3 position) => Refresh(spawner.ClearedDust, spawner.TotalDust);

    private void Refresh(int done, int total) => label.Set(string.Format(format, done, total));
}
