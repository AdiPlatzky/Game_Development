using TMPro;
using UnityEngine;

public class CluePresenter : MonoBehaviour
{
    [SerializeField] private DustSpawner dustSpawner;
    [SerializeField] private TMP_Text cluePrefab;

    private void OnEnable()
    {
        if (dustSpawner == null || cluePrefab == null)
        {
            Debug.LogError("Assign the DustSpawner and Clue Prefab.", this);
            return;
        }
        dustSpawner.ClueRevealed += ShowClue;
    }

    private void OnDisable()
    {
        if (dustSpawner != null)
            dustSpawner.ClueRevealed -= ShowClue;
    }

    private void ShowClue(string value, Vector3 position)
    {
        TMP_Text clue = Instantiate(cluePrefab, position, Quaternion.identity);
        clue.text = value;
    }
}
