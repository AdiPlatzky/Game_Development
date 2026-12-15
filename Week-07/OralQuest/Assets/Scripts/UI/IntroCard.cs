using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The opening card of the guided first visit. It teaches by showing, not by long text:
/// one short sentence and an animated mouth. It closes on the button or on the first repetition.
/// </summary>
public class IntroCard : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private GameObject card;
    [SerializeField] private Button startButton;

    private void OnEnable()
    {
        levelLoader.LevelStarted += OnLevelStarted;
        spawner.LeafCleared += OnLeafCleared;
        startButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        levelLoader.LevelStarted -= OnLevelStarted;
        spawner.LeafCleared -= OnLeafCleared;
        startButton.onClick.RemoveListener(Close);
    }

    private void OnLevelStarted(LevelDefinition level) => card.SetActive(level.guided);

    private void OnLeafCleared(int index, Vector3 position) => Close();

    private void Close() => card.SetActive(false);
}
