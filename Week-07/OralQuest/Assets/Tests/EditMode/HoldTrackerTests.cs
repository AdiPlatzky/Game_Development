using NUnit.Framework;

public class HoldTrackerTests
{
    private const float Threshold = 0.5f;
    private const float Required = 5f;
    private const float Above = 0.9f;
    private const float Below = 0.1f;
    private const float Step = 0.5f;

    private HoldTracker tracker;

    [SetUp]
    public void CreateTracker() => tracker = new HoldTracker(Threshold, Required);

    [Test]
    public void HoldingLongEnough_CompletesExactlyOnce()
    {
        int completions = 0;
        for (int i = 0; i < 40; i++)
        {
            if (tracker.Feed(true, Above, Step)) completions++;
        }
        Assert.AreEqual(1, completions);
        Assert.AreEqual(1f, tracker.Progress, 0.0001f);
        Assert.IsTrue(tracker.Completed);
    }

    [Test]
    public void Progress_FillsLinearly()
    {
        tracker.Feed(true, Above, 2.5f);
        Assert.AreEqual(0.5f, tracker.Progress, 0.0001f);
    }

    [Test]
    public void NotYetFull_ReturnsFalse()
    {
        Assert.IsFalse(tracker.Feed(true, Above, 4.9f));
        Assert.IsFalse(tracker.Completed);
    }

    [Test]
    public void ValueDrops_ProgressPausesThenDrains()
    {
        tracker.DrainPerSecond = 0.1f;
        tracker.Feed(true, Above, 2.5f);
        tracker.Feed(true, Below, 1f);
        Assert.AreEqual(0.4f, tracker.Progress, 0.0001f);
    }

    [Test]
    public void ZeroDrain_ProgressJustPauses()
    {
        tracker.DrainPerSecond = 0f;
        tracker.Feed(true, Above, 2.5f);
        tracker.Feed(true, Below, 10f);
        Assert.AreEqual(0.5f, tracker.Progress, 0.0001f);
    }

    [Test]
    public void FaceLost_DoesNotFillEvenWithHighValue()
    {
        tracker.Feed(false, Above, 3f);
        Assert.AreEqual(0f, tracker.Progress);
    }

    [Test]
    public void FaceLostMidHold_ProgressDrainsButNeverFails()
    {
        tracker.Feed(true, Above, 2.5f);
        tracker.Feed(false, Above, 1f);
        Assert.Less(tracker.Progress, 0.5f);
        Assert.Greater(tracker.Progress, 0f);
        Assert.IsFalse(tracker.Completed);
        Assert.IsTrue(tracker.Feed(true, Above, 10f));
    }

    [Test]
    public void LongPause_ProgressStopsAtZero()
    {
        tracker.Feed(true, Above, 1f);
        tracker.Feed(true, Below, 1000f);
        Assert.AreEqual(0f, tracker.Progress);
    }

    [Test]
    public void FlickeringAroundThreshold_StillGainsOverall()
    {
        tracker.DrainPerSecond = 0.05f;
        for (int i = 0; i < 100 && !tracker.Completed; i++)
        {
            tracker.Feed(true, i % 2 == 0 ? Above : Below, Step);
        }
        Assert.IsTrue(tracker.Completed);
    }

    [Test]
    public void ValueExactlyAtThreshold_Counts()
    {
        tracker.Feed(true, Threshold, 1f);
        Assert.Greater(tracker.Progress, 0f);
    }

    [Test]
    public void NegativeOrZeroOrNaNDelta_IsIgnored()
    {
        tracker.Feed(true, Above, 1f);
        float before = tracker.Progress;
        tracker.Feed(true, Above, -1f);
        tracker.Feed(true, Above, 0f);
        tracker.Feed(true, Above, float.NaN);
        Assert.AreEqual(before, tracker.Progress);
    }

    [Test]
    public void NaNValue_CountsAsNotHolding()
    {
        tracker.Feed(true, Above, 1f);
        float before = tracker.Progress;
        tracker.Feed(true, float.NaN, 1f);
        Assert.Less(tracker.Progress, before);
    }

    [Test]
    public void AfterCompletion_StaysFullAndDoesNotRepeat()
    {
        tracker.Feed(true, Above, 100f);
        Assert.IsFalse(tracker.Feed(false, Below, 100f));
        Assert.AreEqual(1f, tracker.Progress);
    }

    [Test]
    public void Reset_AllowsCompletingAgain()
    {
        tracker.Feed(true, Above, 100f);
        tracker.Reset();
        Assert.AreEqual(0f, tracker.Progress);
        Assert.IsTrue(tracker.Feed(true, Above, 100f));
    }

    [Test]
    public void Properties_AreClamped()
    {
        tracker.DrainPerSecond = -3f;
        Assert.AreEqual(0f, tracker.DrainPerSecond);
        tracker.RequiredSeconds = -1f;
        Assert.AreEqual(HoldTracker.MinRequiredSeconds, tracker.RequiredSeconds);
        Assert.AreEqual(0f, new HoldTracker(Threshold, 0f).Progress);
    }

    [Test]
    public void ShorterRequiredSeconds_CompletesSooner()
    {
        tracker.RequiredSeconds = 1f;
        Assert.IsTrue(tracker.Feed(true, Above, 1f));
    }
}
