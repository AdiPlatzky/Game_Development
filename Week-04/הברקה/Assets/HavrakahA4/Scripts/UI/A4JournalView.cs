using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows each new clue and keeps the list of everything found.</summary>
public sealed class A4JournalView : MonoBehaviour
{
    [SerializeField] private A4PuzzleState puzzle;
    [SerializeField] private Text counterText;
    [SerializeField] private Text journalText;
    [SerializeField] private GameObject toast;
    [SerializeField] private Text toastText;
    [SerializeField, Min(1f)] private float toastDuration = 6f;
    [SerializeField, Min(10)] private int journalLineLength = 62;
    [SerializeField, Min(10)] private int toastLineLength = 52;
    [Header("Texts")]
    [SerializeField] private string counterFormat = "רמזים: {0}";

    private readonly List<string> clues = new List<string>();
    private float hideToastAt;

    private void OnEnable()
    {
        if (puzzle != null) puzzle.ClueFound += AddClue;
    }

    private void OnDisable()
    {
        if (puzzle != null) puzzle.ClueFound -= AddClue;
    }

    private void Start()
    {
        counterText.text = A4Rtl.Display(string.Format(counterFormat, clues.Count));
        toast.SetActive(false);
    }

    private void Update()
    {
        if (toast.activeSelf && Time.time >= hideToastAt) toast.SetActive(false);
    }

    private void AddClue(string description, int total)
    {
        clues.Add(description);
        counterText.text = A4Rtl.Display(string.Format(counterFormat, total));
        var journal = new List<string>();
        for (int i = 0; i < clues.Count; i++)
            journal.Add(A4Rtl.Display("• " + clues[i], journalLineLength));
        journalText.text = string.Join("\n", journal);
        toastText.text = A4Rtl.Display(description, toastLineLength);
        toast.SetActive(true);
        hideToastAt = Time.time + toastDuration;
    }
}
