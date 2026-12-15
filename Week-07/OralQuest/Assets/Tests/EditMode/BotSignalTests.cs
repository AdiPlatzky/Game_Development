using System.Collections.Generic;
using NUnit.Framework;

/// <summary>
/// Fast tests of the simulated patient against the real RepetitionSequence. They need no scene.
/// The regular tests check the simulation itself; the [Explicit] tests answer playtest questions
/// Q3 (noise tolerance) and Q4 (smallest detectable jaw amplitude) with a binary search, each value
/// evaluated on the same seeds, and write a CSV sweep to BalanceReports (project root).
/// </summary>
public class BotSignalTests
{
    private const int AttemptsPerRun = 40;
    private const int SeedsPerValue = 5;
    private const int FirstSeed = 1;
    private const float MaxWrongFraction = 0.05f;

    // Q3 search grid: sigma = step * SigmaPerStep, from 0 to 0.3.
    private const float SigmaPerStep = 0.01f;
    private const int MaxSigmaStep = 30;
    private const int MinTolerableSigmaStep = 5;

    // Q4 search grid: amplitude = 1 - step * AmplitudePerStep, from 1.0 down to 0.3.
    private const float AmplitudePerStep = 0.01f;
    private const int MaxAmplitudeStep = 70;
    private const float Q4SignalNoise = 0.02f;
    private const float Q4LowestPlausibleBoundary = 0.50f;
    private const float Q4HighestPlausibleBoundary = 0.70f;

    private RepetitionThresholds thresholds;

    [SetUp]
    public void CreateDefaultThresholds() => thresholds = new RepetitionThresholds();

    // ------------------------------------------------------------ the simulation itself

    [Test]
    public void IdealPatient_EveryRepetitionIsDetectedExactlyOnce()
    {
        SignalRunResult result = SignalSimulation.Run(PatientProfile.Ideal(), thresholds, AttemptsPerRun, FirstSeed);

        Assert.AreEqual(AttemptsPerRun, result.Attempts);
        Assert.AreEqual(AttemptsPerRun, result.Detected);
        Assert.AreEqual(0, result.Missed);
        Assert.AreEqual(0, result.DoubleCounted);
    }

    [Test]
    public void SameSeed_GivesTheSameStory()
    {
        PatientProfile profile = PatientProfile.Typical();
        SignalRunResult a = SignalSimulation.Run(profile, thresholds, AttemptsPerRun, 7);
        SignalRunResult b = SignalSimulation.Run(profile, thresholds, AttemptsPerRun, 7);

        Assert.AreEqual(a.Detected, b.Detected);
        Assert.AreEqual(a.Missed, b.Missed);
        Assert.AreEqual(a.DoubleCounted, b.DoubleCounted);
        Assert.AreEqual(a.SimulatedSeconds, b.SimulatedSeconds, 1e-3f);
    }

    [Test]
    public void AJawThatNeverOpensFarEnough_IsNeverCounted()
    {
        PatientProfile profile = PatientProfile.Ideal();
        profile.PeakJawOpen = thresholds.openJawThreshold - 0.25f;

        SignalRunResult result = SignalSimulation.Run(profile, thresholds, AttemptsPerRun, FirstSeed);

        Assert.AreEqual(0, result.Detected);
        Assert.AreEqual(AttemptsPerRun, result.Missed);
    }

    [Test]
    public void Fatigue_ShrinksTheAmplitudeButNotBelowTheFloor()
    {
        PatientProfile profile = PatientProfile.Typical();
        var patient = new SimulatedPatient(profile, FirstSeed);
        Assert.AreEqual(1f, patient.FatigueFactor, 1e-4f);

        const float TenMinutes = 600f;
        for (float t = 0f; t < TenMinutes; t += SignalSimulation.FrameSeconds)
            patient.Step(SignalSimulation.FrameSeconds, false);

        Assert.Less(patient.FatigueFactor, 1f);
        Assert.AreEqual(profile.FatigueFloor, patient.FatigueFactor, 1e-4f);
    }

    [Test]
    public void LostFace_InTheMiddleOfAGesture_CostsTheRepetition()
    {
        PatientProfile profile = PatientProfile.Ideal();
        profile.FaceLostPerSecond = 1000f;       // the face is lost at once and for a long time
        profile.FaceLostSeconds = 1000f;

        SignalRunResult result = SignalSimulation.Run(profile, thresholds, 3, FirstSeed);

        Assert.AreEqual(0, result.Detected);
        Assert.AreEqual(result.Attempts, result.Missed);
    }

    [Test]
    public void Tally_CountsMissedAndDoubleCountedRepetitions()
    {
        var tally = new RepetitionTally();
        tally.Detected();          // before any attempt: spurious, counts as double
        tally.AttemptStarted();    // attempt 1: counted once (correct)
        tally.Detected();
        tally.AttemptStarted();    // attempt 2: missed
        tally.AttemptStarted();    // attempt 3: counted twice
        tally.Detected();
        tally.Detected();

        Assert.AreEqual(3, tally.Attempts);
        Assert.AreEqual(4, tally.Detections);
        Assert.AreEqual(1, tally.Missed);
        Assert.AreEqual(2, tally.DoubleCounted);
    }

    [Test]
    public void BinarySearch_FindsTheLargestPassingValue()
    {
        Assert.AreEqual(7, ParameterSearch.LargestPassing(0, 20, value => value <= 7));
        Assert.AreEqual(-1, ParameterSearch.LargestPassing(0, 20, value => false));
        Assert.AreEqual(20, ParameterSearch.LargestPassing(0, 20, value => true));
    }

    // ------------------------------------------------------------ Q3 and Q4

    /// <summary>
    /// Q3: How much Gaussian noise on the face signal (sigma 0..0.3) can RepetitionSequence tolerate before
    /// repetitions are double counted or missed? Reports the sigma where more than 5% of repetitions are wrong.
    /// </summary>
    [Test, Explicit("Q3: noise tolerance search, run by hand.")]
    public void Q3_NoiseTolerance_SigmaWhereMoreThanFivePercentAreWrong()
    {
        float WrongAt(int step) => AggregateWrongFraction(PatientProfile.Ideal(),
            profile => profile.NoiseSigma = step * SigmaPerStep);

        int best = ParameterSearch.LargestPassing(0, MaxSigmaStep, step => WrongAt(step) <= MaxWrongFraction);

        var rows = new List<string>();
        for (int step = 0; step <= MaxSigmaStep; step++)
            rows.Add(CsvReport.Number(step * SigmaPerStep) + "," + CsvReport.Number(WrongAt(step)));
        string path = CsvReport.Write("Q3_NoiseTolerance_sweep.csv", "sigma,wrong_fraction", rows);

        string answer = best >= MaxSigmaStep
            ? "no sigma up to " + CsvReport.Number(MaxSigmaStep * SigmaPerStep) + " breaks the 5% limit"
            : "more than 5% of repetitions are wrong from sigma " + CsvReport.Number((best + 1) * SigmaPerStep) +
              " (largest tolerated sigma " + CsvReport.Number(best * SigmaPerStep) + ")";
        TestContext.WriteLine("Q3: " + answer + ". Sweep: " + path);

        Assert.GreaterOrEqual(best, 0, "Even a perfect signal is not counted correctly.");
        Assert.GreaterOrEqual(best, MinTolerableSigmaStep,
            "RepetitionSequence should tolerate at least sigma " + CsvReport.Number(MinTolerableSigmaStep * SigmaPerStep));
    }

    /// <summary>
    /// Q4: What is the smallest peak jaw-open amplitude (1.0 down to 0.3) at which a patient's repetitions are
    /// still detected? INFORMATION FOR THE THERAPIST: a patient whose jaw opens less than this value needs a lower
    /// openJawThreshold in the Inspector. The game never changes thresholds by itself or by level.
    /// </summary>
    [Test, Explicit("Q4: amplitude search, run by hand.")]
    public void Q4_SmallestDetectableJawAmplitude()
    {
        float WrongAt(int step) => AggregateWrongFraction(PatientProfile.Ideal(), profile =>
        {
            profile.NoiseSigma = Q4SignalNoise;
            profile.PeakJawOpen = 1f - step * AmplitudePerStep;
        });

        // Larger step = smaller amplitude = harder to detect, so "passes" is true for small steps.
        int best = ParameterSearch.LargestPassing(0, MaxAmplitudeStep, step => WrongAt(step) <= MaxWrongFraction);

        var rows = new List<string>();
        for (int step = 0; step <= MaxAmplitudeStep; step++)
            rows.Add(CsvReport.Number(1f - step * AmplitudePerStep) + "," + CsvReport.Number(WrongAt(step)));
        string path = CsvReport.Write("Q4_JawAmplitude_sweep.csv", "peak_jaw_open,wrong_fraction", rows);

        float smallest = 1f - best * AmplitudePerStep;
        TestContext.WriteLine("Q4: repetitions are still detected down to a peak jaw opening of " + CsvReport.Number(smallest) +
                              " (current openJawThreshold " + CsvReport.Number(thresholds.openJawThreshold) +
                              "). Below this the therapist should lower the threshold for the patient. Sweep: " + path);

        Assert.GreaterOrEqual(best, 0, "Even a full jaw opening is not detected.");
        Assert.That(smallest, Is.InRange(Q4LowestPlausibleBoundary, Q4HighestPlausibleBoundary),
            "The boundary should sit near the open-jaw threshold plus the noise margin.");
    }

    private float AggregateWrongFraction(PatientProfile baseProfile, System.Action<PatientProfile> change)
    {
        PatientProfile profile = baseProfile.Clone();
        change(profile);

        int attempts = 0;
        int wrong = 0;
        for (int i = 0; i < SeedsPerValue; i++)
        {
            SignalRunResult result = SignalSimulation.Run(profile, thresholds, AttemptsPerRun, FirstSeed + i);
            attempts += result.Attempts;
            wrong += result.Missed + result.DoubleCounted;
        }
        return attempts == 0 ? 1f : (float)wrong / attempts;
    }
}
