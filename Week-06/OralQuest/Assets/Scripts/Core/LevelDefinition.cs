using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>When the hint for the seed puzzle is shown.</summary>
public enum HintMode { Immediate, AfterMistake, OnRequest }

/// <summary>
/// One level: the map (positions of the leaf piles, in the order they are cleared)
/// and the game parameters that change with difficulty.
/// The repetition count is the therapist's setting and is the same on every difficulty level.
/// </summary>
[Serializable]
public class LevelDefinition
{
    public string title = "";
    [TextArea] public string description = "";
    [Tooltip("True for the first visit: shows the intro card and step by step prompts.")]
    public bool guided;
    [Min(1)] public int repetitions = 5;
    [Min(1)] public int seedChoices = 1;
    public HintMode hint = HintMode.Immediate;
    [Min(0)] public int decorations = 3;
    [Tooltip("Position of each leaf pile in world units, in the order they are cleared.")]
    public Vector2[] leafPositions = Array.Empty<Vector2>();
}

/// <summary>The default levels. The same data is stored in an asset the Inspector can edit.</summary>
public static class LevelDefaults
{
    public const int TutorialRepetitions = 3;
    public const int TherapistRepetitions = 5;

    public static List<LevelDefinition> Create()
    {
        return new List<LevelDefinition>
        {
            new LevelDefinition
            {
                title = "ביקור ראשון",
                description = "היכרות קצרה עם הגינה",
                guided = true,
                repetitions = TutorialRepetitions,
                seedChoices = 1,
                hint = HintMode.Immediate,
                decorations = 3,
                leafPositions = new[] { new Vector2(-1.6f, 0f), new Vector2(0f, 0f), new Vector2(1.6f, 0f) },
            },
            new LevelDefinition
            {
                title = "נביט",
                description = "שורה אחת, זרע אחד",
                repetitions = TherapistRepetitions,
                seedChoices = 1,
                hint = HintMode.Immediate,
                decorations = 3,
                leafPositions = new[]
                {
                    new Vector2(-2.4f, 0f), new Vector2(-1.2f, 0f), new Vector2(0f, 0f),
                    new Vector2(1.2f, 0f), new Vector2(2.4f, 0f),
                },
            },
            new LevelDefinition
            {
                title = "ניצן",
                description = "ערוגה מזגזגת, שני זרעים",
                repetitions = TherapistRepetitions,
                seedChoices = 2,
                hint = HintMode.AfterMistake,
                decorations = 6,
                leafPositions = new[]
                {
                    new Vector2(-2.4f, 0.9f), new Vector2(-1.2f, -0.6f), new Vector2(0f, 0.9f),
                    new Vector2(1.2f, -0.6f), new Vector2(2.4f, 0.9f),
                },
            },
            new LevelDefinition
            {
                title = "פריחה",
                description = "ערוגה פזורה, ארבעה זרעים",
                repetitions = TherapistRepetitions,
                seedChoices = 4,
                hint = HintMode.OnRequest,
                decorations = 10,
                leafPositions = new[]
                {
                    new Vector2(-2.2f, 1.0f), new Vector2(1.5f, -0.7f), new Vector2(-0.5f, -1.0f),
                    new Vector2(2.4f, 1.1f), new Vector2(0.3f, 0.9f),
                },
            },
        };
    }

    public static List<SeedKind> CreateSeedPool()
    {
        return new List<SeedKind>
        {
            new SeedKind("צהוב", new Color(1f, 0.85f, 0.2f)),
            new SeedKind("אדום", new Color(0.9f, 0.2f, 0.25f)),
            new SeedKind("ורוד", new Color(1f, 0.55f, 0.75f)),
            new SeedKind("כחול", new Color(0.35f, 0.55f, 1f)),
            new SeedKind("סגול", new Color(0.65f, 0.4f, 0.9f)),
        };
    }
}
