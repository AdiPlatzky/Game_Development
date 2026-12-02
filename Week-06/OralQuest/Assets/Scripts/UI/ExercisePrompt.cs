using UnityEngine;

/// <summary>Shows the one instruction the player needs right now: open, then pucker.</summary>
public class ExercisePrompt : MonoBehaviour
{
    [SerializeField] private OralMovementDetector detector;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private HebrewLabel label;
    [SerializeField] private GameObject container;
    [SerializeField] private string openInstruction = "פתחו את הפה לאט";
    [SerializeField] private string puckerInstruction = "עכשיו כווצו את השפתיים";

    private void OnEnable()
    {
        detector.StageChanged += ShowStage;
        spawner.Completed += Hide;
        ShowStage(detector.Stage);
    }

    private void OnDisable()
    {
        detector.StageChanged -= ShowStage;
        spawner.Completed -= Hide;
    }

    private void ShowStage(RepetitionSequence.Stage stage)
    {
        if (spawner.IsComplete) return;
        container.SetActive(true);
        label.Set(stage == RepetitionSequence.Stage.WaitOpen ? openInstruction : puckerInstruction);
    }

    private void Hide() => container.SetActive(false);
}
