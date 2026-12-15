using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class LevelTests
{
    // Same values the scene uses: wind column width and the visible play area.
    private const float ColumnGap = 1.2f;
    private const float PileSize = 1.2f;
    private const float HalfWidth = 3f;
    private const float MinY = -4f;
    private const float MaxY = 4f;
    private const float AvatarBelow = 2.6f;

    private List<LevelDefinition> levels;

    [SetUp]
    public void LoadLevels() => levels = LevelDefaults.Create();

    [Test]
    public void ThereAreFourLevels_TutorialAndThreeDifficulties()
    {
        Assert.AreEqual(4, levels.Count);
        Assert.IsTrue(levels[0].guided);
        for (int i = 1; i < levels.Count; i++) Assert.IsFalse(levels[i].guided);
    }

    [Test]
    public void DifficultyLevels_ChangeTheGameButNotTheRepetitions()
    {
        for (int i = 1; i < levels.Count; i++)
            Assert.AreEqual(LevelDefaults.TherapistRepetitions, levels[i].repetitions, levels[i].title);
    }

    [Test]
    public void DifficultyLevels_GetHarderStepByStep()
    {
        Assert.Less(levels[1].seedChoices, levels[2].seedChoices);
        Assert.Less(levels[2].seedChoices, levels[3].seedChoices);
        Assert.Less(levels[1].decorations, levels[2].decorations);
        Assert.Less(levels[2].decorations, levels[3].decorations);
    }

    [Test]
    public void EveryMap_HasOnePileForEachRepetition()
    {
        foreach (LevelDefinition level in levels)
            Assert.AreEqual(level.repetitions, level.leafPositions.Length, level.title);
    }

    [Test]
    public void EveryMap_LetsTheWindReachEveryPile()
    {
        foreach (LevelDefinition level in levels)
            Assert.IsTrue(LayoutRules.WindPathsAreClear(level.leafPositions, ColumnGap), level.title);
    }

    [Test]
    public void EveryMap_StaysInsideTheVisibleArea()
    {
        foreach (LevelDefinition level in levels)
            Assert.IsTrue(LayoutRules.InsideBounds(level.leafPositions, HalfWidth, MinY, MaxY, AvatarBelow), level.title);
    }

    [Test]
    public void EveryMap_HasNoOverlappingPiles()
    {
        foreach (LevelDefinition level in levels)
            Assert.IsTrue(LayoutRules.NoOverlap(level.leafPositions, PileSize), level.title);
    }

    [Test]
    public void ThreeDifficultyMaps_AreDifferentFromEachOther()
    {
        CollectionAssert.AreNotEqual(levels[1].leafPositions, levels[2].leafPositions);
        CollectionAssert.AreNotEqual(levels[2].leafPositions, levels[3].leafPositions);
    }

    [Test]
    public void LayoutRules_BlockedColumn_IsDetected()
    {
        // The second pile is below the first, in the same column, and is cleared later.
        var piles = new[] { new Vector2(0f, 1f), new Vector2(0.2f, -1f) };
        Assert.IsFalse(LayoutRules.WindPathsAreClear(piles, ColumnGap));
    }

    [Test]
    public void LayoutRules_ClearingTheLowerPileFirst_IsAllowed()
    {
        var piles = new[] { new Vector2(0.2f, -1f), new Vector2(0f, 1f) };
        Assert.IsTrue(LayoutRules.WindPathsAreClear(piles, ColumnGap));
    }

    [Test]
    public void LayoutRules_OutOfBounds_IsDetected()
    {
        var piles = new[] { new Vector2(5f, 0f) };
        Assert.IsFalse(LayoutRules.InsideBounds(piles, HalfWidth, MinY, MaxY, AvatarBelow));
    }

    [Test]
    public void LayoutRules_OverlappingPiles_AreDetected()
    {
        var piles = new[] { new Vector2(0f, 0f), new Vector2(0.5f, 0f) };
        Assert.IsFalse(LayoutRules.NoOverlap(piles, PileSize));
    }
}
