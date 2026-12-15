using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Bots for a visit in the yard. An idle player must not move the garden forward, a simulated patient
/// must finish the visit, and a balance run measures how long a visit takes for each number of steps.
/// The bots only set the mouth signal, make the choices and listen to the session's events.
/// </summary>
public class YardVisitTests
{
    private const float FrameSeconds = SignalSimulation.FrameSeconds;
    private const float MaxVisitSeconds = 900f;
    private const float IdleSeconds = 30f;
    private const float ChoiceSeconds = 4f;
    private const float HoldReactionSeconds = 1f;
    private const float HalfRepetitionSeconds = 0.8f;
    private const int Games = 10;
    private const int MaxStagesMeasured = 8;
    private const float Strong = 0.8f;
    private const string DailyVisitsKey = "oralquest.dailyvisits";

    private float savedCaptureDeltaTime;
    private YardSave savedYard;
    private ProgressLog savedProgress;
    private string savedDailyVisits;
    private GameObject root;

    [SetUp]
    public void SetUp()
    {
        savedCaptureDeltaTime = Time.captureDeltaTime;
        Time.captureDeltaTime = FrameSeconds;
        // The tests write the same saves as the game, so the real ones are kept aside.
        savedYard = YardStore.Load();
        savedProgress = TherapistStore.LoadProgress();
        savedDailyVisits = PlayerPrefs.GetString(DailyVisitsKey, "");
    }

    [TearDown]
    public void TearDown()
    {
        if (root != null) Object.DestroyImmediate(root);
        Time.captureDeltaTime = savedCaptureDeltaTime;
        YardStore.Save(savedYard);
        TherapistStore.SaveProgress(savedProgress);
        PlayerPrefs.SetString(DailyVisitsKey, savedDailyVisits);
        PlayerPrefs.Save();
    }

    [Test, Category("Smoke")]
    public async Task IdlePlayer_DoesNotMoveTheGardenForward()
    {
        YardSession session = Create(out _);
        YardSave yard = YardSave.Parse(null);
        session.Begin(yard, new TherapistSettings());
        session.ChooseJob(session.Jobs[0]);

        for (float seconds = 0f; seconds < IdleSeconds; seconds += FrameSeconds)
            await Awaitable.NextFrameAsync();

        Assert.AreEqual(YardSession.Phase.Moving, session.Current, "The gardener should be waiting at the first step.");
        Assert.AreEqual(0, yard.ActivePlot.stagesDone);
        Assert.AreEqual(0f, session.Progress);
    }

    [Test]
    public async Task SimulatedPatient_FinishesVisitsUntilTheBedIsDone()
    {
        YardSave yard = YardSave.Parse(null);
        var settings = new TherapistSettings { stagesPerVisit = 3 };
        int visits = 0;

        while (!yard.plots[0].IsFinished)
        {
            Assert.Less(visits, GardenPlot.StageCount, "The bed never finishes.");
            float seconds = await PlayVisit(yard, settings, visits + 1);
            Assert.Less(seconds, MaxVisitSeconds, "The visit got stuck.");
            visits++;
        }

        Assert.AreEqual(GardenPlot.StageCount, visits, "A bed moves one step in a visit.");
        Assert.IsNotEmpty(yard.plots[0].bedType);
    }

    [Test]
    public async Task EndedVisit_StaysEnded_UntilTheNextPartOfTheDay()
    {
        YardSave yard = YardSave.Parse(null);
        await PlayVisit(yard, new TherapistSettings(), 1);
        YardSession session = Create(out _);

        session.Resume(yard, new TherapistSettings(), yard.visitSlot);
        Assert.AreEqual(YardSession.Phase.Closed, session.Current);

        session.Resume(yard, new TherapistSettings(), "another slot");
        Assert.AreEqual(YardSession.Phase.Picking, session.Current);
    }

    /// <summary>A player who presses anything at any moment must still get to the end of the visit.</summary>
    [Test]
    public async Task RandomPresses_NeverLeaveTheVisitStuck()
    {
        for (int seed = 1; seed <= Games; seed++)
        {
            var random = new System.Random(seed);
            YardSession session = Create(out _);
            session.Begin(YardSave.Parse(null), new TherapistSettings { repetitions = 2 });

            float seconds = 0f;
            while (session.Current != YardSession.Phase.Finished && seconds < MaxVisitSeconds)
            {
                await Awaitable.NextFrameAsync();
                seconds += Time.deltaTime;
                switch (random.Next(40))
                {
                    case 0: session.ReportManual(); break;
                    case 1:
                        if (session.Jobs.Count > 0) session.ChooseJob(session.Jobs[random.Next(session.Jobs.Count)]);
                        break;
                    case 2: session.ChooseBed("flowers"); break;
                    case 3: session.ChooseDesign("straw", "pot", random.Next(-1, YardSave.SpotCount + 1)); break;
                    case 4:
                        if (random.Next(20) == 0) session.EndVisit();
                        break;
                }
            }
            Assert.AreEqual(YardSession.Phase.Finished, session.Current, "Stuck with seed " + seed);
        }
    }

    [Test, Category("Balance")]
    public async Task VisitLength_ByStepsPerVisit()
    {
        var rows = new List<string>();
        for (int steps = 1; steps <= MaxStagesMeasured; steps++)
        {
            float sum = 0f;
            for (int seed = 1; seed <= Games; seed++)
            {
                var settings = new TherapistSettings { stagesPerVisit = steps };
                float seconds = await PlayVisit(YardSave.Parse(null), settings, seed);
                Assert.Less(seconds, MaxVisitSeconds, "The visit got stuck.");
                sum += seconds;
            }
            rows.Add(steps + "," + CsvReport.Number(sum / Games));
        }
        CsvReport.Write("Q1_YardVisit_StepsPerVisit.csv", "stepsPerVisit,meanVisitSeconds", rows);
    }

    private YardSession Create(out ScriptedMouthSource mouth)
    {
        if (root != null) Object.DestroyImmediate(root);
        root = new GameObject("Yard under test");
        root.SetActive(false);
        mouth = root.AddComponent<ScriptedMouthSource>();
        var session = root.AddComponent<YardSession>();
        typeof(YardSession).GetField("mouth", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(session, mouth);
        root.SetActive(true);
        return session;
    }

    /// <summary>Plays one visit with a typical patient and returns its length in simulated seconds.</summary>
    private async Task<float> PlayVisit(YardSave yard, TherapistSettings settings, int seed)
    {
        YardSession session = Create(out ScriptedMouthSource mouth);
        var patient = new SimulatedPatient(PatientProfile.Typical(), seed);
        float inStep = 0f;
        session.StageStarted += stage => inStep = 0f;
        session.PickingStarted += () => inStep = 0f;
        session.Begin(yard, settings);

        float seconds = 0f;
        while (session.Current != YardSession.Phase.Finished && seconds < MaxVisitSeconds)
        {
            await Awaitable.NextFrameAsync();
            float dt = Time.deltaTime;
            seconds += dt;
            inStep += dt;
            mouth.Signal = new MouthSignal { hasFace = true };

            // The bot works at the first place offered that is waiting for care: the first unfinished bed.
            if (session.Current == YardSession.Phase.Picking)
            {
                if (inStep < ChoiceSeconds) continue;
                inStep = 0f;
                session.ChooseJob(session.Jobs[0]);
            }
            else if (session.Current == YardSession.Phase.Choosing && inStep >= ChoiceSeconds)
            {
                if (session.Stage == GardeningStage.Sow) session.ChooseBed("lettuce");
                else session.ChooseDesign("stone", "pot", 0);
            }
            else if (session.Current == YardSession.Phase.Moving)
            {
                mouth.Signal = SignalFor(GardeningStageCatalog.MovementOf(session.Stage), patient, dt, inStep);
            }
        }
        return seconds;
    }

    private static MouthSignal SignalFor(StageMovement movement, SimulatedPatient patient, float dt, float inStep)
    {
        if (movement == StageMovement.OpenPucker)
        {
            FaceSample sample = patient.Step(dt, true);
            return new MouthSignal { hasFace = sample.HasFace, jawOpen = sample.JawOpen, pucker = sample.MouthPucker };
        }

        PatientProfile profile = PatientProfile.Typical();
        var signal = new MouthSignal { hasFace = true, jawOpen = profile.RestJaw, pucker = profile.RestPucker };
        if (inStep < HoldReactionSeconds) return signal;
        // A repeated movement: one half, then the other.
        bool first = Mathf.Repeat(inStep - HoldReactionSeconds, 2f * HalfRepetitionSeconds) < HalfRepetitionSeconds;
        switch (movement)
        {
            case StageMovement.Pucker: signal.pucker = profile.PeakPucker; break;
            case StageMovement.HoldSmile: signal.smile = Strong; break;
            case StageMovement.JawRight: signal.jawRight = Strong; break;
            case StageMovement.JawLeft: signal.jawLeft = Strong; break;
            case StageMovement.JawSideToSide:
                if (first) signal.jawRight = Strong;
                else signal.jawLeft = Strong;
                break;
            case StageMovement.OpenClose:
                if (first) signal.jawOpen = profile.PeakJawOpen;
                break;
            case StageMovement.OpenLipCover:
                if (first) signal.jawOpen = profile.PeakJawOpen;
                else signal.lipCover = Strong;
                break;
            case StageMovement.LipsInOut:
                if (first) signal.lipRoll = Strong;
                break;
            case StageMovement.SmilePucker:
                if (first) signal.smile = Strong;
                else signal.pucker = profile.PeakPucker;
                break;
        }
        return signal;
    }
}
