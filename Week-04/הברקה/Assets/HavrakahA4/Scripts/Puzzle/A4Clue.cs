using UnityEngine;

public sealed class A4Clue : MonoBehaviour
{
    [SerializeField] private A4PuzzleState puzzle;
    [SerializeField] private string clueId = "clue";
    [SerializeField, TextArea] private string description = "Something looks unusual.";
    [SerializeField] private string title = "";

    public string Title => title;

    public void Configure(A4PuzzleState owner, string id, string clueDescription, string clueTitle = "")
    {
        title = clueTitle;
        puzzle = owner;
        clueId = id;
        description = clueDescription;
    }

    public void Inspect()
    {
        if (puzzle == null) { Debug.LogError("A4Clue missing Puzzle State: " + name); return; }
        puzzle.RegisterClue(clueId, description);
    }
}
