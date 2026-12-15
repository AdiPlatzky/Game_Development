using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows the one instruction the player needs right now. During the extra chores it is the chore's
/// instruction; afterwards it is the wind exercise: open, then pucker.
/// </summary>
public class ExercisePrompt : MonoBehaviour
{
    [SerializeField] private OralMovementDetector detector;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private HebrewLabel label;
    [SerializeField] private GameObject container;
    [Tooltip("Optional. Without it only the wind instructions are shown.")]
    [SerializeField] private ChoreSession choreSession;
    [SerializeField] private string openInstruction = "פתחו את הפה לאט";
    [SerializeField] private string puckerInstruction = "עכשיו כווצו את השפתיים";

    private void OnEnable()
    {
        detector.StageChanged += ShowStage;
        spawner.Completed += Hide;
        if (choreSession != null)
        {
            choreSession.VisitPlanned += ShowPlanned;
            choreSession.StageStarted += ShowChore;
            choreSession.AllExtraStagesCompleted += ShowCurrentWindStage;
        }
        ShowStage(detector.Stage);
    }

    private void OnDisable()
    {
        detector.StageChanged -= ShowStage;
        spawner.Completed -= Hide;
        if (choreSession != null)
        {
            choreSession.VisitPlanned -= ShowPlanned;
            choreSession.StageStarted -= ShowChore;
            choreSession.AllExtraStagesCompleted -= ShowCurrentWindStage;
        }
    }

    private void ShowStage(RepetitionSequence.Stage stage)
    {
        if (spawner.IsComplete) return;
        if (choreSession != null && choreSession.IsRunning) return;
        container.SetActive(true);
        label.Set(stage == RepetitionSequence.Stage.WaitOpen ? openInstruction : puckerInstruction);
    }

    private void ShowPlanned(IReadOnlyList<ChoreDefinition> planned)
    {
        if (planned.Count > 0) ShowChore(planned[0]);
    }

    private void ShowChore(ChoreDefinition chore)
    {
        if (chore == null || spawner.IsComplete) return;
        container.SetActive(true);
        label.Set(chore.instruction);
    }

    private void ShowCurrentWindStage() => ShowStage(detector.Stage);

    private void Hide() => container.SetActive(false);
}
