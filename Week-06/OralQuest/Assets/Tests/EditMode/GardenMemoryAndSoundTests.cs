using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GardenMemoryTests
{
    private const int Slots = 4;
    private static readonly Color Pink = new Color(1f, 0.5f, 0.75f);
    private static readonly Color Yellow = new Color(1f, 0.85f, 0.2f);

    [Test]
    public void NewMemory_IsEmptyAndFirstVisitIsNumberOne()
    {
        var memory = new GardenMemory();
        Assert.AreEqual(0, memory.flowers.Count);
        Assert.AreEqual(1, memory.NextVisitNumber);
    }

    [Test]
    public void AddVisit_StoresOneFlowerPerRepetitionAndCountsTheVisit()
    {
        var memory = new GardenMemory();
        memory.AddVisit(Pink, 3, Slots);
        Assert.AreEqual(3, memory.flowers.Count);
        Assert.AreEqual(1, memory.visits);
        Assert.AreEqual(2, memory.NextVisitNumber);
    }

    [Test]
    public void AddVisit_FillsDifferentSlotsInOrder()
    {
        var memory = new GardenMemory();
        memory.AddVisit(Pink, 3, Slots);
        CollectionAssert.AreEqual(new[] { 0, 1, 2 }, memory.flowers.Select(f => f.slot).ToArray());
    }

    [Test]
    public void AddVisit_WhenFull_ReplacesTheOldestFlowers()
    {
        var memory = new GardenMemory();
        memory.AddVisit(Pink, Slots, Slots);
        memory.AddVisit(Yellow, 2, Slots);

        Assert.AreEqual(Slots, memory.flowers.Count);
        Assert.AreEqual(Yellow.r, memory.flowers.First(f => f.slot == 0).Color.r, 0.0001f);
        Assert.AreEqual(Yellow.g, memory.flowers.First(f => f.slot == 1).Color.g, 0.0001f);
        Assert.AreEqual(Pink.g, memory.flowers.First(f => f.slot == 2).Color.g, 0.0001f);
    }

    [Test]
    public void AddVisit_NeverUsesASlotOutsideTheGarden()
    {
        var memory = new GardenMemory();
        for (int visit = 0; visit < 10; visit++) memory.AddVisit(Pink, 5, Slots);
        Assert.IsTrue(memory.flowers.All(f => f.slot >= 0 && f.slot < Slots));
        Assert.AreEqual(memory.flowers.Count, memory.flowers.Select(f => f.slot).Distinct().Count());
    }

    [Test]
    public void AddVisit_ZeroSlotsThrows()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => new GardenMemory().AddVisit(Pink, 1, 0));
    }

    [Test]
    public void Json_RoundTripKeepsEverything()
    {
        var memory = new GardenMemory();
        memory.AddVisit(Pink, 3, Slots);
        GardenMemory loaded = GardenMemory.Parse(memory.ToJson());
        Assert.AreEqual(memory.visits, loaded.visits);
        Assert.AreEqual(memory.nextSlot, loaded.nextSlot);
        Assert.AreEqual(3, loaded.flowers.Count);
        Assert.AreEqual(Pink.g, loaded.flowers[0].Color.g, 0.0001f);
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase("garbage")]
    [TestCase("{\"visits\":-4}")]
    public void Parse_BadText_GivesAnEmptyGarden(string text)
    {
        GardenMemory memory = GardenMemory.Parse(text);
        Assert.AreEqual(0, memory.visits);
        Assert.AreEqual(0, memory.flowers.Count);
    }
}

public class AmbientSynthTests
{
    private const int Rate = 8000;

    [Test]
    public void Wind_HasTheRequestedLengthAndStaysInRange()
    {
        float[] wind = AmbientSynth.Wind(Rate, 1f, 0.05f, 3);
        Assert.AreEqual(Rate, wind.Length);
        Assert.IsTrue(wind.All(sample => sample >= -1f && sample <= 1f));
        Assert.AreEqual(1f, wind.Max(Mathf.Abs), 0.01f);
    }

    [Test]
    public void Wind_SameSeedSameSound_DifferentSeedDifferentSound()
    {
        CollectionAssert.AreEqual(AmbientSynth.Wind(Rate, 0.5f, 0.05f, 3), AmbientSynth.Wind(Rate, 0.5f, 0.05f, 3));
        CollectionAssert.AreNotEqual(AmbientSynth.Wind(Rate, 0.5f, 0.05f, 3), AmbientSynth.Wind(Rate, 0.5f, 0.05f, 4));
    }

    [Test]
    public void Wind_SmallerSmoothingGivesASofterSound()
    {
        float Roughness(float[] samples)
        {
            float total = 0f;
            for (int i = 1; i < samples.Length; i++) total += Mathf.Abs(samples[i] - samples[i - 1]);
            return total / samples.Length;
        }
        Assert.Less(Roughness(AmbientSynth.Wind(Rate, 1f, 0.01f, 3)), Roughness(AmbientSynth.Wind(Rate, 1f, 0.5f, 3)));
    }

    [Test]
    public void Chirp_StartsAndEndsSilentAndNeverClips()
    {
        float[] chirp = AmbientSynth.Chirp(Rate, 0.2f, 2000f, 3000f, 20f, 0.03f);
        Assert.AreEqual(Mathf.CeilToInt(Rate * 0.2f), chirp.Length);
        Assert.AreEqual(0f, chirp[0], 0.001f);
        Assert.AreEqual(0f, chirp[chirp.Length - 1], 0.01f);
        Assert.IsTrue(chirp.All(sample => Mathf.Abs(sample) <= 1f));
    }

    [Test]
    public void Chirp_IsLoudestInTheMiddle()
    {
        float[] chirp = AmbientSynth.Chirp(Rate, 0.2f, 2000f, 3000f, 20f, 0.03f);
        int quarter = chirp.Length / 4;
        float Peak(int from, int to) => chirp.Skip(from).Take(to - from).Max(Mathf.Abs);
        Assert.Greater(Peak(quarter, 3 * quarter), Peak(0, quarter / 4));
    }
}
