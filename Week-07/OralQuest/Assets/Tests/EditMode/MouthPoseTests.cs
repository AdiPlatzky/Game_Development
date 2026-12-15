using System.Collections.Generic;
using NUnit.Framework;

/// <summary>Tests of the mouth mirror's decisions and of the therapist's history lines.</summary>
public class MouthPoseTests
{
    private const float Margin = 0.01f;

    private readonly RepetitionThresholds repetition = new RepetitionThresholds();
    private readonly HoldThresholds hold = new HoldThresholds();

    private MouthPose Classify(float jaw = 0f, float pucker = 0f, float smile = 0f, bool hasFace = true) =>
        new MouthPoseClassifier(repetition, hold).Classify(
            new MouthSignal { hasFace = hasFace, jawOpen = jaw, pucker = pucker, smile = smile });

    [Test]
    public void NoFace_WinsOverEveryMeasurement()
    {
        Assert.AreEqual(MouthPose.NoFace, Classify(1f, 1f, 1f, false));
    }

    [Test]
    public void EachPose_StartsExactlyAtItsThreshold()
    {
        Assert.AreEqual(MouthPose.Open, Classify(jaw: repetition.openJawThreshold));
        Assert.AreEqual(MouthPose.Pucker, Classify(pucker: repetition.puckerThreshold));
        Assert.AreEqual(MouthPose.Smile, Classify(smile: hold.smileThreshold));
        Assert.AreEqual(MouthPose.Rest, Classify(jaw: repetition.openJawThreshold - Margin));
        Assert.AreEqual(MouthPose.Rest, Classify(pucker: repetition.puckerThreshold - Margin));
        Assert.AreEqual(MouthPose.Rest, Classify(smile: hold.smileThreshold - Margin));
    }

    [Test]
    public void OpenWithPuckeredLips_IsNotOpen()
    {
        float jaw = repetition.openJawThreshold;
        float pucker = repetition.openPuckerMax + Margin;
        Assert.AreNotEqual(MouthPose.Open, Classify(jaw, pucker));
    }

    [Test]
    public void PuckerAndSmileTogether_CountsAsPucker()
    {
        Assert.AreEqual(MouthPose.Pucker, Classify(pucker: 1f, smile: 1f));
    }

    [Test]
    public void JawToASide_IsNamedByItsSide_EvenWithAnOpenMouth()
    {
        var classifier = new MouthPoseClassifier(repetition, hold);
        var shape = new ShapeThresholds();
        var signal = new MouthSignal { hasFace = true, jawOpen = 1f, jawRight = shape.jawSideThreshold };
        Assert.AreEqual(MouthPose.JawRight, classifier.Classify(signal));
        signal.jawRight = 0f;
        signal.jawLeft = shape.jawSideThreshold;
        Assert.AreEqual(MouthPose.JawLeft, classifier.Classify(signal));
    }

    [Test]
    public void RolledLips_AndUpperLipOverLower_AreShown()
    {
        var classifier = new MouthPoseClassifier(repetition, hold);
        var shape = new ShapeThresholds();
        var signal = new MouthSignal { hasFace = true, lipCover = shape.lipCoverThreshold };
        Assert.AreEqual(MouthPose.LipCover, classifier.Classify(signal));
        var lipsIn = new MouthSignal { hasFace = true, lipRoll = shape.lipsInThreshold };
        Assert.AreEqual(MouthPose.LipsIn, classifier.Classify(lipsIn));
    }

    [Test]
    public void TherapistThresholds_AreRespected()
    {
        var strict = new RepetitionThresholds { openJawThreshold = 0.9f };
        var classifier = new MouthPoseClassifier(strict, hold);
        var signal = new MouthSignal { hasFace = true, jawOpen = strict.openJawThreshold - Margin };
        Assert.AreEqual(MouthPose.Rest, classifier.Classify(signal));
    }

    /// <summary>Lower and upper lip roll, typical values from the camera recordings of 14.12.</summary>
    [TestCase(0.93f, 0.63f, true, TestName = "LipCover_UpperOverLower_Counts")]
    [TestCase(0.34f, 0.05f, true, TestName = "LipCover_GentleUpperOverLower_Counts")]
    [TestCase(0.15f, 0.10f, false, TestName = "LipCover_LowerOverUpper_DoesNotCount")]
    [TestCase(0.97f, 0.90f, false, TestName = "LipCover_BothLipsIn_DoesNotCount")]
    public void LipCover_TellsTheDirectionApart(float lower, float upper, bool counts)
    {
        float cover = MouthSignal.LipCoverOf(lower, upper);
        Assert.AreEqual(counts, cover >= new ShapeThresholds().lipCoverThreshold);
    }

    [Test]
    public void HistoryLines_ShowShortDate_AndNeutralCounts()
    {
        var day = new DayProgress { date = "2026-12-13", visits = 1, repetitions = 12, holds = 2 };
        Assert.AreEqual("13/12: ביקורים 1, חזרות 12, החזקות 2", DayProgressText.Line(day));
        Assert.AreEqual(DayProgressText.Empty, DayProgressText.Lines(new List<DayProgress>()));
    }
}
