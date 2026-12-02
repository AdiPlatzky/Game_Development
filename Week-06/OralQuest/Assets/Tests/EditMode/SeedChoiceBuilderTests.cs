using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class SeedChoiceBuilderTests
{
    private readonly List<SeedKind> pool = LevelDefaults.CreateSeedPool();
    private const int ManySeeds = 200;

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(4)]
    public void Build_ReturnsTheRequestedNumberOfDistinctPackets(int count)
    {
        SeedChoiceSet set = SeedChoiceBuilder.Build(pool, count, 7);
        Assert.AreEqual(count, set.Options.Count);
        Assert.AreEqual(count, set.Options.Select(o => o.hebrewName).Distinct().Count());
    }

    [Test]
    public void Build_CorrectIndexIsAlwaysInRange()
    {
        for (int seed = 0; seed < ManySeeds; seed++)
        {
            SeedChoiceSet set = SeedChoiceBuilder.Build(pool, 4, seed);
            Assert.That(set.CorrectIndex, Is.InRange(0, set.Options.Count - 1));
            Assert.AreSame(set.Options[set.CorrectIndex], set.Correct);
        }
    }

    [Test]
    public void Build_SameSeedGivesSameResult()
    {
        SeedChoiceSet first = SeedChoiceBuilder.Build(pool, 4, 42);
        SeedChoiceSet second = SeedChoiceBuilder.Build(pool, 4, 42);
        CollectionAssert.AreEqual(
            first.Options.Select(o => o.hebrewName).ToList(),
            second.Options.Select(o => o.hebrewName).ToList());
        Assert.AreEqual(first.CorrectIndex, second.CorrectIndex);
    }

    [Test]
    public void Build_CorrectPacketIsNotAlwaysInTheMiddle()
    {
        var positions = new HashSet<int>();
        for (int seed = 0; seed < ManySeeds; seed++)
            positions.Add(SeedChoiceBuilder.Build(pool, 4, seed).CorrectIndex);
        Assert.AreEqual(4, positions.Count);
    }

    [Test]
    public void Build_MoreChoicesThanPoolIsClamped()
    {
        Assert.AreEqual(pool.Count, SeedChoiceBuilder.Build(pool, 99, 1).Options.Count);
    }

    [Test]
    public void Build_EmptyPoolThrows()
    {
        Assert.Throws<System.ArgumentException>(() => SeedChoiceBuilder.Build(new List<SeedKind>(), 2, 1));
    }
}
