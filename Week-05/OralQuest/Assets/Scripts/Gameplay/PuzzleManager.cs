using System;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private DustSpawner dustSpawner;

    private bool puzzleSolved;
    public bool IsAvailable => dustSpawner != null && dustSpawner.IsComplete && !puzzleSolved;
    public string SecretCode => dustSpawner != null ? dustSpawner.SecretCode : "";

    public event Action PuzzleAvailable;
    public event Action WrongAnswer;

    private void OnEnable()
    {
        if (dustSpawner != null)
            dustSpawner.Completed += OnDustCompleted;
    }

    private void OnDisable()
    {
        if (dustSpawner != null)
            dustSpawner.Completed -= OnDustCompleted;
    }

    private void OnDustCompleted()
    {
        if (IsAvailable)
            PuzzleAvailable?.Invoke();
    }

    public void ChooseDrawer(string selectedCode)
    {
        if (!IsAvailable)
            return;

        if (selectedCode == null || selectedCode.Trim() != SecretCode.Trim())
        {
            WrongAnswer?.Invoke();
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager is missing.", this);
            return;
        }

        puzzleSolved = true;
        GameManager.Instance.CompleteLevel(
            dustSpawner.ClearedDust, dustSpawner.TotalDust, SecretCode.Trim());
    }
}
