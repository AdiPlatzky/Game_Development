using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The "עשיתי" button (and the Space key): reports a repetition by hand.
/// For players without a camera, and for exercises the camera cannot see.
/// </summary>
public class ManualRepetitionButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private OralMovementDetector detector;
    [SerializeField] private DustSpawner spawner;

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

    private void Report() => detector.ReportManualRepetition();

    private void Hide() => button.gameObject.SetActive(false);
}
