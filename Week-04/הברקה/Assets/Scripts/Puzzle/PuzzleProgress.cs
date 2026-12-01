
using System;
using UnityEngine;

public class PuzzleProgress : MonoBehaviour
{
    public event Action<string, int> OnClueFound;

    public int CluesFound { get; private set; }

    public void RegisterClue(string description)
    {
        CluesFound++;
        OnClueFound?.Invoke(description, CluesFound);
    }
}
