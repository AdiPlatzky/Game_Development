using System;
using UnityEngine;

/// <summary>The row of numbers at the top of the yard. It only reads; it changes nothing.</summary>
public class YardStatsView : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private HebrewLabel jobs;
    [SerializeField] private HebrewLabel visits;
    [SerializeField] private HebrewLabel days;

    [SerializeField, Tooltip("{0} = done, {1} = jobs in a visit.")]
    private string jobsFormat = "משימות: {0} מתוך {1}";
    [SerializeField, Tooltip("{0} = visits made today, {1} = visits in a day.")]
    private string visitsFormat = "ביקורים היום: {0} מתוך {1}";
    [SerializeField, Tooltip("{0} = days with practice.")]
    private string daysFormat = "ימי תרגול: {0}";

    private void OnEnable()
    {
        session.PickingStarted += Show;
        session.StageStarted += OnStage;
        session.StageCompleted += OnStage;
        session.VisitFinished += Show;
        session.VisitClosed += Show;
    }

    private void OnDisable()
    {
        session.PickingStarted -= Show;
        session.StageStarted -= OnStage;
        session.StageCompleted -= OnStage;
        session.VisitFinished -= Show;
        session.VisitClosed -= Show;
    }

    private void Start() => Show();

    private void OnStage(GardeningStage stage) => Show();

    private void Show()
    {
        ProgressLog log = TherapistStore.LoadProgress();
        // Before the visit has started there is nothing to count yet.
        jobs.gameObject.SetActive(session.Yard != null);
        if (session.Yard != null) jobs.Set(string.Format(jobsFormat, session.JobsDone, session.JobsPerVisit));
        visits.Set(string.Format(visitsFormat, YardStats.VisitsToday(log, DateTime.Now), YardStats.VisitsPerDay));
        days.Set(string.Format(daysFormat, YardStats.PracticeDays(log)));
    }
}
