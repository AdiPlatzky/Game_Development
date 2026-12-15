using System;
using NUnit.Framework;

public class AlternationSequenceTests
{
    private const float BigSmile = 0.9f;
    private const float NoSmile = 0.05f;
    private const float StrongPucker = 0.9f;
    private const float NoPucker = 0.05f;
    private const float ClosedJaw = 0.1f;
    private const float WideJaw = 0.9f;

    private AlternationSequence sequence;

    [SetUp]
    public void CreateSequence() => sequence = new AlternationSequence(new AlternationThresholds());

    [Test]
    public void SmileThenPucker_CompletesOneRepetition()
    {
        Assert.IsFalse(sequence.Feed(true, BigSmile, NoPucker, ClosedJaw));
        Assert.AreEqual(AlternationSequence.Stage.WaitPucker, sequence.Current);
        Assert.IsTrue(sequence.Feed(true, NoSmile, StrongPucker, ClosedJaw));
        Assert.AreEqual(AlternationSequence.Stage.WaitSmile, sequence.Current);
    }

    [Test]
    public void PuckerFirst_DoesNotCount()
    {
        Assert.IsFalse(sequence.Feed(true, NoSmile, StrongPucker, ClosedJaw));
        Assert.AreEqual(AlternationSequence.Stage.WaitSmile, sequence.Current);
    }

    [Test]
    public void SmileTwice_DoesNotCount()
    {
        sequence.Feed(true, BigSmile, NoPucker, ClosedJaw);
        Assert.IsFalse(sequence.Feed(true, BigSmile, NoPucker, ClosedJaw));
    }

    [Test]
    public void FaceLost_ResetsToWaitSmile()
    {
        sequence.Feed(true, BigSmile, NoPucker, ClosedJaw);
        Assert.IsFalse(sequence.Feed(false, NoSmile, StrongPucker, ClosedJaw));
        Assert.AreEqual(AlternationSequence.Stage.WaitSmile, sequence.Current);
        Assert.IsFalse(sequence.Feed(true, NoSmile, StrongPucker, ClosedJaw));
    }

    [Test]
    public void PuckerWithWideOpenJaw_DoesNotCount()
    {
        sequence.Feed(true, BigSmile, NoPucker, ClosedJaw);
        Assert.IsFalse(sequence.Feed(true, NoSmile, StrongPucker, WideJaw));
    }

    [Test]
    public void SmileAndPuckerTogether_DoesNotCompleteAnything()
    {
        Assert.IsFalse(sequence.Feed(true, BigSmile, StrongPucker, ClosedJaw));
        Assert.AreEqual(AlternationSequence.Stage.WaitSmile, sequence.Current);
    }

    [Test]
    public void WeakSmile_DoesNotAdvance()
    {
        sequence.Feed(true, 0.3f, NoPucker, ClosedJaw);
        Assert.AreEqual(AlternationSequence.Stage.WaitSmile, sequence.Current);
    }

    [Test]
    public void FiveRepetitions_AreCounted()
    {
        int count = 0;
        for (int i = 0; i < 5; i++)
        {
            sequence.Feed(true, BigSmile, NoPucker, ClosedJaw);
            if (sequence.Feed(true, NoSmile, StrongPucker, ClosedJaw)) count++;
        }
        Assert.AreEqual(5, count);
    }

    [Test]
    public void Reset_GoesBackToWaitSmile()
    {
        sequence.Feed(true, BigSmile, NoPucker, ClosedJaw);
        sequence.Reset();
        Assert.AreEqual(AlternationSequence.Stage.WaitSmile, sequence.Current);
    }

    [Test]
    public void NullThresholds_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new AlternationSequence(null));
    }
}
