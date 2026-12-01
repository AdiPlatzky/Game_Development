
using UnityEngine;

public class PuzzleClue : MonoBehaviour
{
    [SerializeField, TextArea]
    private string description = "A clue was found.";

    [SerializeField]
    private PuzzleProgress progress;

    public bool WasInspected { get; private set; }

    public void Inspect()
    {
        if (WasInspected)
            return;

        if (progress == null)
        {
            Debug.LogWarning("PuzzleProgress is missing!");
            return;
        }

        WasInspected = true;
        progress.RegisterClue(description);

        Debug.Log("CLUE FOUND: " + description);
    }
}
