using System;
using UnityEngine;

/// <summary>
/// One garden chore that carries a speech-therapy exercise. The numbers belong to the therapist
/// and never change with the game level or difficulty.
/// </summary>
[Serializable]
public class ChoreDefinition
{
    public string id = "";
    [Tooltip("Short Hebrew title shown to the player.")]
    public string title = "";
    [Tooltip("One Hebrew line that tells the player what to do.")]
    public string instruction = "";
    [Tooltip("The garden picture (metaphor) behind the exercise.")]
    [TextArea] public string metaphor = "";
    public ChoreKind kind = ChoreKind.Repetition;
    [Tooltip("Repetitions (used by Repetition and Alternate chores). Set by the therapist.")]
    [Min(1)] public int repetitions = ChoreCatalog.DefaultRepetitions;
    [Tooltip("Seconds to hold the pose (used by Hold chores). Set by the therapist.")]
    [Min(0.5f)] public float holdSeconds = ChoreCatalog.DefaultHoldSeconds;
    [Tooltip("The therapist handout this exercise comes from.")]
    public string sourceHandout = "";
}
