using System;
using Garden.Core;
using UnityEngine;

/// <summary>
/// Turns face measurements into "one exercise repetition completed" events.
/// The decision itself lives in <see cref="RepetitionSequence"/>, which is unit tested.
/// A manual report (the "עשיתי" button) counts exactly like a detected repetition.
/// </summary>
public class OralMovementDetector : MonoBehaviour
{
    [SerializeField] private FaceLandmarkDetector detector;
    [Tooltip("Set by the speech therapist. Never changed by the game level.")]
    [SerializeField] private RepetitionThresholds thresholds = new RepetitionThresholds();

    private RepetitionSequence sequence;
    private RepetitionSequence.Stage lastStage;

    // Created on first use, because other scripts may ask for the stage before our Awake runs.
    private RepetitionSequence Sequence => sequence ??= new RepetitionSequence(thresholds);

    public event Action MovementCompleted;
    public event Action<RepetitionSequence.Stage> StageChanged;

    public RepetitionSequence.Stage Stage => Sequence.Current;

    private void Awake()
    {
        lastStage = Sequence.Current;
    }

    private void Update()
    {
        if (detector == null)
            return;

        bool completed = Sequence.Feed(detector.HasFace, detector.JawOpen, detector.MouthPucker);
        if (Sequence.Current != lastStage)
        {
            lastStage = Sequence.Current;
            StageChanged?.Invoke(lastStage);
        }
        if (completed)
            MovementCompleted?.Invoke();
    }

    /// <summary>For players without a camera, or for exercises the camera cannot see.</summary>
    public void ReportManualRepetition() => MovementCompleted?.Invoke();

    private void OnDisable()
    {
        Sequence.Reset();
    }
}
