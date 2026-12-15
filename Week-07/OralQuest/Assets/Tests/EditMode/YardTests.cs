using NUnit.Framework;

public class YardTests
{
    private static StageMeter Meter(StageMovement movement, int repetitions = 2, float holdSeconds = 2f) =>
        new StageMeter(movement, new TherapistSettings { repetitions = repetitions, holdSeconds = holdSeconds },
            new HoldThresholds(), new RepetitionThresholds(), 0f);

    private static MouthSignal Open => new MouthSignal { hasFace = true, jawOpen = 0.9f };
    private static MouthSignal Pucker => new MouthSignal { hasFace = true, pucker = 0.9f };
    private static MouthSignal Smile => new MouthSignal { hasFace = true, smile = 0.9f };

    [Test]
    public void OpenThenPucker_CountsTheTherapistRepetitions()
    {
        StageMeter meter = Meter(StageMovement.OpenPucker);

        meter.Feed(Open, 0.1f);
        Assert.IsTrue(meter.Feed(Pucker, 0.1f));
        Assert.IsFalse(meter.Completed);
        meter.Feed(Open, 0.1f);
        meter.Feed(Pucker, 0.1f);

        Assert.IsTrue(meter.Completed);
        Assert.AreEqual(2, meter.RepetitionsDone);
    }

    private static MouthSignal Rest => new MouthSignal { hasFace = true };
    private static MouthSignal JawRight => new MouthSignal { hasFace = true, jawRight = 0.8f };
    private static MouthSignal JawLeft => new MouthSignal { hasFace = true, jawLeft = 0.8f };

    private static void AssertCounts(StageMovement movement, MouthSignal first, MouthSignal second)
    {
        StageMeter meter = Meter(movement, 2);
        meter.Feed(first, 0.1f);
        Assert.IsTrue(meter.Feed(second, 0.1f), movement + " was not counted.");
        meter.Feed(Rest, 0.1f);
        meter.Feed(first, 0.1f);
        meter.Feed(second, 0.1f);
        Assert.IsTrue(meter.Completed);
    }

    [Test]
    public void EveryRepeatedMovement_IsCounted()
    {
        AssertCounts(StageMovement.OpenLipCover, Open, new MouthSignal { hasFace = true, lipCover = 0.4f });
        AssertCounts(StageMovement.OpenClose, Open, Rest);
        AssertCounts(StageMovement.LipsInOut, new MouthSignal { hasFace = true, lipRoll = 0.9f }, Rest);
        AssertCounts(StageMovement.JawSideToSide, JawRight, JawLeft);
        AssertCounts(StageMovement.JawSideToSide, JawLeft, JawRight);
        AssertCounts(StageMovement.SmilePucker, Smile, Pucker);
    }

    [Test]
    public void OpenAndClose_WithoutTheLipOverTheLip_IsNotTheSoilExercise()
    {
        StageMeter meter = Meter(StageMovement.OpenLipCover);
        meter.Feed(Open, 0.1f);

        Assert.IsFalse(meter.Feed(Rest, 0.1f));
    }

    [Test]
    public void JawToOneSideOnly_IsNotSideToSide()
    {
        StageMeter meter = Meter(StageMovement.JawSideToSide);
        meter.Feed(JawRight, 0.1f);
        meter.Feed(Rest, 0.1f);

        Assert.IsFalse(meter.Feed(JawRight, 0.1f));
    }

    [TestCase(StageMovement.JawRight)]
    [TestCase(StageMovement.JawLeft)]
    [TestCase(StageMovement.Pucker)]
    [TestCase(StageMovement.HoldSmile)]
    public void Hold_CompletesOnlyWithItsOwnMovement(StageMovement movement)
    {
        MouthSignal right = movement == StageMovement.JawRight ? JawRight
            : movement == StageMovement.JawLeft ? JawLeft
            : movement == StageMovement.Pucker ? Pucker : Smile;
        MouthSignal wrong = movement == StageMovement.JawRight ? JawLeft
            : movement == StageMovement.JawLeft ? JawRight
            : movement == StageMovement.HoldSmile ? Open : Smile;
        StageMeter meter = Meter(movement);

        meter.Feed(wrong, 5f);
        Assert.IsFalse(meter.Completed);
        meter.Feed(right, 1f);
        meter.Feed(default, 1f);
        Assert.IsFalse(meter.Completed);
        meter.Feed(right, 1.1f);

        Assert.IsTrue(meter.Completed);
    }

    [Test]
    public void ManualPress_CountsOneRepetitionOrTheWholeHold()
    {
        StageMeter repetitions = Meter(StageMovement.OpenPucker);
        repetitions.Manual();
        Assert.IsFalse(repetitions.Completed);
        repetitions.Manual();
        Assert.IsTrue(repetitions.Completed);

        StageMeter hold = Meter(StageMovement.HoldSmile);
        hold.Manual();
        Assert.IsTrue(hold.Completed);
    }

    [Test]
    public void Yard_SurvivesSaving_AndDamagedTextGivesAFreshYard()
    {
        YardSave yard = YardSave.Parse(null);
        Assert.IsTrue(yard.Place("pot", 2));
        Assert.IsFalse(yard.Place("tree", 2), "A taken spot stays as it is.");
        Assert.IsFalse(yard.Place("tree", YardSave.SpotCount));
        yard.pathType = "stone";
        yard.ActivePlot.bedType = "lettuce";

        YardSave loaded = YardSave.Parse(yard.ToJson());

        Assert.AreEqual("pot", loaded.ItemAt(2));
        Assert.AreEqual("stone", loaded.pathType);
        Assert.AreEqual("lettuce", loaded.ActivePlot.bedType);
        Assert.AreEqual(YardSave.PlotCount, YardSave.Parse("{broken").plots.Count);
    }

    [Test]
    public void SuggestedBed_IsTheFirstUnfinishedOne()
    {
        YardSave yard = YardSave.Parse(null);
        yard.plots[0].stagesDone = GardenPlot.StageCount;

        Assert.AreEqual(1, yard.SuggestedPlot());
    }
}
