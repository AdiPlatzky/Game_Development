using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The "עשיתי" button (and the Space key): reports a repetition by hand.
/// For players without a camera, and for exercises the camera cannot see.
/// While an extra chore runs, the press goes to that chore instead of blowing leaves.
/// </summary>
public class ManualRepetitionButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private OralMovementDetector detector;
    [SerializeField] private DustSpawner spawner;
    [Tooltip("Optional. Without it every press goes to the wind exercise.")]
    [SerializeField] private ChoreSession choreSession;

    private void OnEnable()
    {
        button.onClick.AddListener(Report);
        spawner.Completed += Hide;
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Report);
        spawner.Completed -= Hide;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && button.gameObject.activeInHierarchy)
            Report();
    }

    private void Report()
    {
        if (choreSession != null && choreSession.TryReportManualRepetition()) return;
        detector.ReportManualRepetition();
    }

    private void Hide() => button.gameObject.SetActive(false);
}
