using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The planting step after all leaves are cleared: the neighbor asks for a flower color
/// and the player picks the matching seed packet. There is no failure: a wrong choice
/// only returns the packet and counts toward the dynamic difficulty advice.
/// </summary>
public class SeedPuzzle : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private DustSpawner dustSpawner;
    [Tooltip("Random seed for the packet order. 0 means a new order every visit.")]
    [SerializeField] private int fixedRandomSeed;

    private LevelDefinition level;
    private SeedChoiceSet choices;
    private bool solved;
    private bool hintShown;
    // A packet that was already tried counts as a mistake only once (a tremor or a double tap
    // must not inflate the number the difficulty advice is based on).
    private readonly HashSet<int> wrongTried = new HashSet<int>();

    /// <summary>Random seed for the packet order. 0 means a new order every visit.</summary>
    public int FixedRandomSeed
    {
        get => fixedRandomSeed;
        set => fixedRandomSeed = value;
    }

    public SeedChoiceSet Choices => choices;
    public LevelDefinition Level => level;
    public bool IsAvailable => choices != null && dustSpawner.IsComplete && !solved;
    public bool HintVisible => hintShown;
    public int WrongChoices { get; private set; }
    public int HelpPresses { get; private set; }

    public event Action PuzzleAvailable;
    public event Action<SeedKind> WrongAnswer;
    public event Action HintChanged;
    public event Action<SeedKind> Solved;

    private void OnEnable()
    {
        levelLoader.LevelStarted += OnLevelStarted;
        dustSpawner.Completed += OnLeavesCleared;
    }

    private void OnDisable()
    {
        levelLoader.LevelStarted -= OnLevelStarted;
        dustSpawner.Completed -= OnLeavesCleared;
    }

    private void OnLevelStarted(LevelDefinition started)
    {
        level = started;
        int seed = fixedRandomSeed != 0 ? fixedRandomSeed : Environment.TickCount;
        choices = SeedChoiceBuilder.Build(levelLoader.Catalog.seedPool, level.seedChoices, seed);
        hintShown = level.hint == HintMode.Immediate;
        wrongTried.Clear();
    }

    private void OnLeavesCleared()
    {
        if (choices != null)
            PuzzleAvailable?.Invoke();
    }

    /// <summary>The "רמז" button. Only meaningful when the level shows hints on request.</summary>
    public void RequestHint()
    {
        if (!IsAvailable || hintShown) return;
        HelpPresses++;
        hintShown = true;
        HintChanged?.Invoke();
    }

    public void Choose(int index)
    {
        if (!IsAvailable || index < 0 || index >= choices.Options.Count) return;

        if (index != choices.CorrectIndex)
        {
            if (!wrongTried.Add(index))
            {
                WrongAnswer?.Invoke(choices.Options[index]);
                return;
            }
            WrongChoices++;
            if (level.hint == HintMode.AfterMistake && !hintShown)
            {
                hintShown = true;
                HintChanged?.Invoke();
            }
            WrongAnswer?.Invoke(choices.Options[index]);
            return;
        }

        solved = true;
        Solved?.Invoke(choices.Correct);
    }
}
