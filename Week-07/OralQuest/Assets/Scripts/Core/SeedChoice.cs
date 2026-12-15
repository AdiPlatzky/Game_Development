using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One kind of seed packet: a Hebrew color name and the color of its flower.</summary>
[Serializable]
public class SeedKind
{
    public string hebrewName;
    public Color color = Color.white;

    public SeedKind(string hebrewName, Color color)
    {
        this.hebrewName = hebrewName;
        this.color = color;
    }
}

/// <summary>The seed packets shown to the player and which one matches the neighbor note.</summary>
public class SeedChoiceSet
{
    public IReadOnlyList<SeedKind> Options { get; }
    public int CorrectIndex { get; }

    public SeedChoiceSet(IReadOnlyList<SeedKind> options, int correctIndex)
    {
        Options = options;
        CorrectIndex = correctIndex;
    }

    public SeedKind Correct => Options[CorrectIndex];
}

/// <summary>
/// Picks the seed packets for a level. The position of the correct packet is random,
/// and the same seed number always gives the same result.
/// </summary>
public static class SeedChoiceBuilder
{
    public static SeedChoiceSet Build(IReadOnlyList<SeedKind> pool, int choiceCount, int randomSeed)
    {
        if (pool == null || pool.Count == 0)
            throw new ArgumentException("The seed pool is empty.", nameof(pool));

        int count = Mathf.Clamp(choiceCount, 1, pool.Count);
        var random = new System.Random(randomSeed);

        // Partial Fisher-Yates shuffle: the first "count" entries are the chosen packets.
        var indices = new List<int>(pool.Count);
        for (int i = 0; i < pool.Count; i++) indices.Add(i);
        for (int i = 0; i < count; i++)
        {
            int swapWith = random.Next(i, indices.Count);
            (indices[i], indices[swapWith]) = (indices[swapWith], indices[i]);
        }

        var options = new List<SeedKind>(count);
        for (int i = 0; i < count; i++) options.Add(pool[indices[i]]);
        return new SeedChoiceSet(options, random.Next(count));
    }
}
