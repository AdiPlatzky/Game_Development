using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public sealed class A4PuzzleState : MonoBehaviour
{
    [SerializeField] private string correctAnswer = "על ראש הגנב בוער הכובע";
    [SerializeField, Min(1)] private int maxAttempts = 5;
    private readonly HashSet<string> discoveredIds = new HashSet<string>();
    private int wrongAttempts;

    public event Action<string, int> ClueFound;
    public event Action PuzzleSolved;
    public event Action PuzzleFailed;
    public int Count => discoveredIds.Count;
    public int AttemptsLeft => Mathf.Max(0, maxAttempts - wrongAttempts);
    public bool IsSolved { get; private set; }
    public bool IsFailed { get; private set; }
    public bool IsOver => IsSolved || IsFailed;

    public bool RegisterClue(string clueId, string description)
    {
        if (IsOver || string.IsNullOrEmpty(clueId) || !discoveredIds.Add(clueId)) return false;
        Debug.Log("CLUE FOUND: " + description);
        ClueFound?.Invoke(description, discoveredIds.Count);
        return true;
    }

    public bool Submit(string attempt)
    {
        if (IsOver) return IsSolved;
        string answer = Normalize(attempt);
        // An empty guess is not an attempt.
        if (answer.Length == 0) return false;
        if (answer != Normalize(correctAnswer))
        {
            wrongAttempts++;
            if (AttemptsLeft == 0)
            {
                IsFailed = true;
                Debug.Log("PUZZLE FAILED!");
                PuzzleFailed?.Invoke();
            }
            return false;
        }
        IsSolved = true;
        Debug.Log("PUZZLE SOLVED!");
        PuzzleSolved?.Invoke();
        return true;
    }

    private static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        // Vowel points (niqqud) must not split a word.
        string letters = Regex.Replace(value, @"\p{M}+", "");
        return Regex.Replace(letters, @"[^\p{L}\p{N}]+", " ").Trim();
    }
}
