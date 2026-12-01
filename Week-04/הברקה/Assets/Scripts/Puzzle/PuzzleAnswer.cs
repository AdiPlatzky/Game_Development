
using System;
using System.Text.RegularExpressions;
using UnityEngine;

public class PuzzleAnswer : MonoBehaviour
{
    [SerializeField]
    private string correctAnswer = "על ראש הגנב בוער הכובע";

    public event Action OnSolved;

    public bool IsSolved { get; private set; }

    public bool SubmitAnswer(string answer)
    {
        if (IsSolved)
            return true;

        if (Normalize(answer) != Normalize(correctAnswer))
            return false;

        IsSolved = true;
        OnSolved?.Invoke();
        return true;
    }

    private string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        return Regex.Replace(
            text.Trim(),
            @"[^\p{L}\p{N}]+",
            " "
        ).Trim();
    }
}
