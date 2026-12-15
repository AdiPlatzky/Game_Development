using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One visit in the yard: the patient looks at the garden and picks a place, the gardener walks there, the
/// patient does the movement (or makes a choice), and the yard keeps what was done at once. The therapist's
/// settings decide the steps, the numbers and how many jobs make a visit. There is no clock and nothing can
/// be lost.
/// </summary>
public class YardSession : MonoBehaviour
{
    public enum Phase { Idle, Picking, Walking, Moving, Choosing, Resting, Finished, Closed }

    [SerializeField] private MouthSignalSource mouth;
    [SerializeField] private HoldThresholds holdThresholds = new HoldThresholds();
    [SerializeField] private RepetitionThresholds repetitionThresholds = new RepetitionThresholds();
    [SerializeField] private ShapeThresholds shapeThresholds = new ShapeThresholds();
    [SerializeField] private AlternationThresholds alternationThresholds = new AlternationThresholds();
    [SerializeField, Range(0f, 1f), Tooltip("Very gentle: a tremor or a lost face must never feel like a punishment.")]
    private float holdDrainPerSecond = 0.03f;
    [SerializeField, Min(0f), Tooltip("Seconds the gardener needs to reach the next step.")]
    private float walkSeconds = 2f;
    [SerializeField, Min(0f)] private float restSeconds = 1.5f;

    private List<YardJob> jobs = new List<YardJob>();
    private YardJob job;
    private StageMeter meter;
    private float timer;

    public Phase Current { get; private set; } = Phase.Idle;
    public YardSave Yard { get; private set; }
    public TherapistSettings Settings { get; private set; }
    /// <summary>What can be chosen now.</summary>
    public IReadOnlyList<YardJob> Jobs => jobs;
    /// <summary>The job being done, or the last one done.</summary>
    public YardJob Job => job;
    public GardeningStage Stage => job.stage;
    /// <summary>Exercise jobs done in this visit (the decorating gift is not counted).</summary>
    public int JobsDone => Yard == null ? 0 : YardJobs.Done(Yard);
    public int JobsPerVisit => Yard == null ? 0 : YardJobs.PerVisit(Yard, Settings);
    public float Progress => meter != null ? meter.Progress : 0f;
    public int RepetitionsDone => meter != null ? meter.RepetitionsDone : 0;
    public float WalkSeconds => walkSeconds;
    /// <summary>Half of a repetition is done, for example the mouth is open and has not closed yet.</summary>
    public bool Halfway => meter != null && meter.Halfway;

    /// <summary>The patient looks over the garden and can choose the next job.</summary>
    public event Action PickingStarted;
    /// <summary>The gardener set out toward a step.</summary>
    public event Action<GardeningStage> WalkStarted;
    /// <summary>The gardener arrived and the step can be done.</summary>
    public event Action<GardeningStage> StageStarted;
    public event Action<float> ProgressChanged;
    public event Action<GardeningStage> StageCompleted;
    public event Action VisitFinished;
    /// <summary>This part of the day's visit is already done: the garden is there to look at.</summary>
    public event Action VisitClosed;
    /// <summary>Something the patient owns changed (bed, path, item).</summary>
    public event Action YardChanged;

    /// <summary>Starts a new visit with the saved yard and the therapist's settings.</summary>
    public void Begin(YardSave yard, TherapistSettings settings)
    {
        Prepare(yard, settings);
        Yard.StartVisit("");
        Run();
    }

    /// <summary>
    /// Goes on with the visit of this part of the day, or opens one if it is a new part. A visit that
    /// already ended stays ended, and what was done in it is not offered again.
    /// </summary>
    public void Resume(YardSave yard, TherapistSettings settings, string slot)
    {
        Prepare(yard, settings);
        if (Yard.visitSlot != slot) Yard.StartVisit(slot);
        Run();
    }

    private void Prepare(YardSave yard, TherapistSettings settings)
    {
        Yard = yard ?? YardStore.Load();
        Settings = (settings ?? new TherapistSettings()).Clamp();
    }

    private void Run()
    {
        YardStore.Save(Yard);
        if (!Yard.visitClosed)
        {
            Pick();
            return;
        }
        Current = Phase.Closed;
        VisitClosed?.Invoke();
    }

    /// <summary>The patient chose a place in the garden. Ignored unless that job is offered now.</summary>
    public void ChooseJob(YardJob chosen)
    {
        if (Current != Phase.Picking) return;
        foreach (YardJob offered in jobs)
        {
            if (offered.Place != chosen.Place) continue;
            job = offered;
            if (job.area == YardArea.Bed) Yard.activePlot = job.plot;
            Walk();
            return;
        }
    }

    /// <summary>"Enough for now": ends the visit early. What was done is already saved.</summary>
    public void EndVisit()
    {
        if (Current == Phase.Picking && JobsDone > 0) Finish();
    }

    private void Update()
    {
        switch (Current)
        {
            case Phase.Walking:
                timer -= Time.deltaTime;
                if (timer <= 0f) Arrive();
                break;
            case Phase.Moving:
                if (mouth == null) break;
                float before = meter.Progress;
                meter.Feed(mouth.Read(), Time.deltaTime);
                if (!Mathf.Approximately(before, meter.Progress)) ProgressChanged?.Invoke(meter.Progress);
                if (meter.Completed) CompleteStage();
                break;
            case Phase.Resting:
                timer -= Time.deltaTime;
                if (timer <= 0f) Next();
                break;
        }
    }

    /// <summary>The "I did it" press. Skips the walk, or counts one repetition (or the whole hold).</summary>
    public void ReportManual()
    {
        if (Current == Phase.Walking) Arrive();
        else if (Current == Phase.Moving)
        {
            meter.Manual();
            ProgressChanged?.Invoke(meter.Progress);
            if (meter.Completed) CompleteStage();
        }
    }

    /// <summary>The sowing choice: which kind of bed this is.</summary>
    public void ChooseBed(string bedType)
    {
        if (Current != Phase.Choosing || Stage != GardeningStage.Sow || string.IsNullOrEmpty(bedType)) return;
        Yard.ActivePlot.bedType = bedType;
        YardChanged?.Invoke();
        CompleteStage();
    }

    /// <summary>The design choice: a path material and one item on a free spot (either may be empty).</summary>
    public void ChooseDesign(string pathType, string itemKind, int spot)
    {
        if (Current != Phase.Choosing || Stage != GardeningStage.Design) return;
        if (!string.IsNullOrEmpty(pathType)) Yard.pathType = pathType;
        Yard.Place(itemKind, spot);
        YardChanged?.Invoke();
        CompleteStage();
    }

    private void Walk()
    {
        meter = null;
        timer = walkSeconds;
        Current = Phase.Walking;
        WalkStarted?.Invoke(Stage);
    }

    private void Arrive()
    {
        StageMovement movement = GardeningStageCatalog.MovementOf(Stage);
        if (movement == StageMovement.Choice) Current = Phase.Choosing;
        else
        {
            meter = new StageMeter(movement, Settings, holdThresholds, repetitionThresholds, holdDrainPerSecond,
                shapeThresholds, alternationThresholds);
            Current = Phase.Moving;
        }
        StageStarted?.Invoke(Stage);
    }

    private void CompleteStage()
    {
        DateTime now = DateTime.Now;
        if (meter != null)
        {
            ProgressLog log = TherapistStore.LoadProgress();
            if (meter.IsHold) log.AddHold(now);
            else log.AddRepetitions(now, meter.RepetitionsDone);
            TherapistStore.SaveProgress(log);
        }

        // Saved at once, so leaving in the middle of a visit keeps what was done.
        if (job.area == YardArea.Bed) Yard.ActivePlot.Complete(Stage);
        else Yard.RecordDay(Stage, DailyVisitLog.DayKey(now));
        Yard.visitWorked.Add(job.Place);
        Yard.visitStages.Add(Stage);
        YardStore.Save(Yard);
        Current = Phase.Resting;
        timer = restSeconds;
        StageCompleted?.Invoke(Stage);
    }

    private void Next() => Pick();

    private void Pick()
    {
        meter = null;
        jobs = YardJobs.Offered(Yard, Settings, DailyVisitLog.DayKey(DateTime.Now));
        if (jobs.Count == 0)
        {
            Finish();
            return;
        }
        Current = Phase.Picking;
        PickingStarted?.Invoke();
    }

    private void Finish()
    {
        Current = Phase.Finished;
        Yard.visitClosed = true;
        YardStore.Save(Yard);
        if (JobsDone > 0)
        {
            DateTime now = DateTime.Now;
            ProgressLog log = TherapistStore.LoadProgress();
            log.AddVisit(now);
            TherapistStore.SaveProgress(log);
            DailyVisitStore.AddVisit(now);
        }
        VisitFinished?.Invoke();
    }
}
