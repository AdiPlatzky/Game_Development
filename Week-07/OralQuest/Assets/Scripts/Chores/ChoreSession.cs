using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Runs the extra garden chores (sun, chicks, bee) of a visit, one after the other, BEFORE the wind
/// chore that clears the leaves. While a chore runs the wind detector is switched off, and the manual
/// "עשיתי" press (see <see cref="TryReportManualRepetition"/>) advances the current chore instead.
/// There is no failure state, no countdown and no punishment: a lost face only pauses the progress.
/// The numbers (repetitions, hold seconds, thresholds) belong to the therapist and never depend on the level.
/// </summary>
public class ChoreSession : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private FaceLandmarkDetector faceDetector;
    [Tooltip("The wind detector. It is switched off while the extra chores run.")]
    [SerializeField] private OralMovementDetector movementDetector;

    [Header("Therapist settings")]
    [Tooltip("Chore ids to use instead of the level defaults: wind, chicks, sun, bee. Empty = defaults.")]
    [SerializeField] private string[] therapistChoreIds = Array.Empty<string>();
    [Tooltip("Chore definitions (repetitions and hold seconds). Empty = the built-in catalog.")]
    [SerializeField] private List<ChoreDefinition> chores = new List<ChoreDefinition>();
    [SerializeField] private HoldThresholds holdThresholds = new HoldThresholds();
    [SerializeField] private AlternationThresholds alternationThresholds = new AlternationThresholds();
    [Tooltip("Only used by a chore of kind Repetition (open the mouth, then pucker).")]
    [SerializeField] private RepetitionThresholds repetitionThresholds = new RepetitionThresholds();
    [Tooltip("How fast a hold bar drains (0 to 1 per second) while the pose is not held. Very gentle on purpose: " +
             "a tremor or a lost face must never feel like a punishment. 0 = the bar only pauses.")]
    [SerializeField, Range(0f, 1f)] private float holdDrainPerSecond = GentleDrainPerSecond;

    [Header("Pace")]
    [Tooltip("Seconds Nechama's welcome stays before the first chore. A manual press skips the wait.")]
    [SerializeField, Min(0f)] private float welcomeSeconds = 3f;
    [Tooltip("Seconds of calm after a chore is done, before the next one.")]
    [SerializeField, Min(0f)] private float restSeconds = 2.5f;

    private const float AverageOfTwo = 0.5f;
    private const float GentleDrainPerSecond = 0.03f;

    private enum State { Idle, Welcome, Active, Resting }

    private State state = State.Idle;
    private List<ChoreDefinition> stages = new List<ChoreDefinition>();
    private int stageIndex = -1;
    private ChoreDefinition current;
    private HoldTracker hold;
    private AlternationSequence alternation;
    private RepetitionSequence repetition;
    private int repetitionsDone;
    private float lastProgress;
    private float timer;
    private bool levelHandled;

    /// <summary>Raised once when the extra chores of the visit are known (only when there are some).</summary>
    public event Action<IReadOnlyList<ChoreDefinition>> VisitPlanned;
    public event Action<ChoreDefinition> StageStarted;
    /// <summary>Progress of the current chore, from 0 to 1.</summary>
    public event Action<float> StageProgress;
    /// <summary>One repetition of a repetition chore was counted. The argument is the count so far.</summary>
    public event Action<int> RepetitionCompleted;
    public event Action<ChoreDefinition> StageCompleted;
    public event Action AllExtraStagesCompleted;

    /// <summary>True from the start of the visit until the last extra chore has been completed.</summary>
    public bool IsRunning => state != State.Idle;

    /// <summary>The chore being performed right now. Null while waiting, resting or when nothing runs.</summary>
    public ChoreDefinition CurrentChore => state == State.Active ? current : null;

    /// <summary>Jaw opening that counts as an open mouth in the chicks chore (for the chicks picture).</summary>
    public float OpenJawThreshold => holdThresholds.openJawThreshold;

    private void OnEnable()
    {
        if (levelLoader != null) levelLoader.LevelStarted += OnLevelStarted;
    }

    private void Start()
    {
        // Safety net: the level was applied before this component subscribed.
        if (!levelHandled && levelLoader != null && levelLoader.Current != null)
            OnLevelStarted(levelLoader.Current);
    }

    private void OnDisable()
    {
        if (levelLoader != null) levelLoader.LevelStarted -= OnLevelStarted;
        if (state != State.Idle)
        {
            state = State.Idle;
            SetWindDetector(true);
        }
    }

    private void OnLevelStarted(LevelDefinition level)
    {
        levelHandled = true;
        int levelIndex = levelLoader != null ? levelLoader.CurrentIndex : 0;
        var planner = new VisitPlanner(chores);
        stages = ChoreStagePlanner.ExtraStages(planner.Plan(levelIndex, therapistChoreIds));
        if (stages.Count == 0) return;

        stageIndex = -1;
        SetWindDetector(false);
        state = State.Welcome;
        timer = welcomeSeconds;
        VisitPlanned?.Invoke(stages);
    }

    private void Update()
    {
        switch (state)
        {
            case State.Welcome:
                timer -= Time.deltaTime;
                if (timer <= 0f) BeginNextStage();
                break;
            case State.Resting:
                timer -= Time.deltaTime;
                if (timer <= 0f) BeginNextStage();
                break;
            case State.Active:
                Measure(Time.deltaTime);
                break;
        }
    }

    /// <summary>
    /// Routes a manual press (button or Space) to the current chore. Returns true when the press was used
    /// by the chore session, false when no extra chore runs and the normal wind flow should get it.
    /// A repetition chore counts one repetition; a hold chore is completed in full.
    /// </summary>
    public bool TryReportManualRepetition()
    {
        switch (state)
        {
            case State.Idle:
                return false;
            case State.Welcome:
                BeginNextStage();
                return true;
            case State.Resting:
                return true;
            default:
                if (current.kind == ChoreKind.Hold) CompleteStage();
                else CountRepetition();
                return true;
        }
    }

    private void BeginNextStage()
    {
        stageIndex++;
        if (stageIndex >= stages.Count)
        {
            Finish();
            return;
        }

        current = stages[stageIndex];
        repetitionsDone = 0;
        lastProgress = 0f;
        hold = null;
        alternation = null;
        repetition = null;
        switch (current.kind)
        {
            case ChoreKind.Hold:
                hold = new HoldTracker(HoldThreshold(current), current.holdSeconds) { DrainPerSecond = holdDrainPerSecond };
                break;
            case ChoreKind.Alternate:
                alternation = new AlternationSequence(alternationThresholds);
                break;
            default:
                repetition = new RepetitionSequence(repetitionThresholds);
                break;
        }

        state = State.Active;
        StageStarted?.Invoke(current);
        StageProgress?.Invoke(0f);
    }

    private void Measure(float deltaSeconds)
    {
        bool hasFace = faceDetector != null && faceDetector.HasFace;
        float jaw = faceDetector != null ? faceDetector.JawOpen : 0f;
        float pucker = faceDetector != null ? faceDetector.MouthPucker : 0f;

        if (hold != null)
        {
            if (hold.Feed(hasFace, HoldValue(current), deltaSeconds)) CompleteStage();
            else ReportProgress(hold.Progress);
        }
        else if (alternation != null)
        {
            if (alternation.Feed(hasFace, Smile(), pucker, jaw)) CountRepetition();
        }
        else if (repetition != null && repetition.Feed(hasFace, jaw, pucker))
        {
            CountRepetition();
        }
    }

    private void CountRepetition()
    {
        repetitionsDone++;
        RepetitionCompleted?.Invoke(repetitionsDone);
        int required = Mathf.Max(1, current.repetitions);
        ReportProgress(Mathf.Clamp01((float)repetitionsDone / required));
        if (repetitionsDone >= required) CompleteStage();
    }

    private void CompleteStage()
    {
        ChoreDefinition finished = current;
        current = null;
        state = State.Resting;
        timer = restSeconds;
        ReportProgress(1f);
        StageCompleted?.Invoke(finished);
    }

    private void Finish()
    {
        state = State.Idle;
        current = null;
        SetWindDetector(true);
        AllExtraStagesCompleted?.Invoke();
    }

    private void ReportProgress(float value)
    {
        if (Mathf.Approximately(value, lastProgress)) return;
        lastProgress = value;
        StageProgress?.Invoke(value);
    }

    private void SetWindDetector(bool on)
    {
        // Disabling resets the detector (its OnDisable), so no half-finished repetition is carried over.
        if (movementDetector != null) movementDetector.enabled = on;
    }

    private float HoldThreshold(ChoreDefinition chore) =>
        chore.id == ChoreCatalog.SunId ? holdThresholds.smileThreshold : holdThresholds.openJawThreshold;

    private float HoldValue(ChoreDefinition chore) =>
        chore.id == ChoreCatalog.SunId ? Smile() : (faceDetector != null ? faceDetector.JawOpen : 0f);

    private float Smile() =>
        faceDetector == null ? 0f : (faceDetector.MouthSmileLeft + faceDetector.MouthSmileRight) * AverageOfTwo;
}
