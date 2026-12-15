using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The therapist's screen: which gardening steps take part, the numbers of the exercise, and what was
/// practiced on the latest days. Every change is saved at once and applies from the next visit.
/// </summary>
public class TherapistPanelView : MonoBehaviour
{
    /// <summary>The switch of one gardening step.</summary>
    [Serializable]
    public class StageRow
    {
        public GardeningStage stage;
        public Toggle toggle;
    }

    /// <summary>A number with a minus and a plus button.</summary>
    [Serializable]
    public class Stepper
    {
        public Button minus;
        public Button plus;
        public HebrewLabel value;
    }

    private const int DaysShown = 7;
    private const float HoldStepSeconds = 1f;

    [SerializeField] private GameObject panel;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private HebrewLabel progressText;

    /// <summary>Filled by the editor builder.</summary>
    public StageRow[] stageRows = Array.Empty<StageRow>();
    /// <summary>Filled by the editor builder.</summary>
    public Stepper repetitions = new Stepper();
    /// <summary>Filled by the editor builder.</summary>
    public Stepper holdSeconds = new Stepper();
    /// <summary>Filled by the editor builder.</summary>
    public Stepper stagesPerVisit = new Stepper();

    private TherapistSettings settings;

    /// <summary>Raised after a change was saved.</summary>
    public event Action<TherapistSettings> SettingsChanged;

    /// <summary>A visit never repeats a movement, so it cannot be longer than the number of movements.</summary>
    private static int MaxStagesPerVisit => Enum.GetValues(typeof(StageMovement)).Length - 1;

    private void Awake()
    {
        openButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
        foreach (StageRow row in stageRows)
        {
            GardeningStage stage = row.stage;
            row.toggle.onValueChanged.AddListener(on => Change(s => s.SetEnabled(stage, on)));
        }
        Wire(repetitions, (s, step) => s.repetitions += step);
        Wire(holdSeconds, (s, step) => s.holdSeconds += step * HoldStepSeconds);
        Wire(stagesPerVisit, (s, step) => s.stagesPerVisit += step);
        panel.SetActive(false);
    }

    public void Open()
    {
        settings = TherapistStore.LoadSettings();
        Refresh();
        progressText.Set(DayProgressText.Lines(TherapistStore.LoadProgress().Latest(DaysShown)));
        panel.SetActive(true);
    }

    public void Close() => panel.SetActive(false);

    private void Wire(Stepper stepper, Action<TherapistSettings, int> apply)
    {
        stepper.minus.onClick.AddListener(() => Change(s => apply(s, -1)));
        stepper.plus.onClick.AddListener(() => Change(s => apply(s, 1)));
    }

    private void Change(Action<TherapistSettings> edit)
    {
        if (settings == null) settings = TherapistStore.LoadSettings();
        edit(settings);
        settings.Clamp();
        settings.stagesPerVisit = Mathf.Min(settings.stagesPerVisit, MaxStagesPerVisit);
        TherapistStore.SaveSettings(settings);
        Refresh();
        SettingsChanged?.Invoke(settings);
    }

    private void Refresh()
    {
        foreach (StageRow row in stageRows) row.toggle.SetIsOnWithoutNotify(settings.IsEnabled(row.stage));
        repetitions.value.Set(settings.repetitions.ToString(CultureInfo.InvariantCulture));
        holdSeconds.value.Set(settings.holdSeconds.ToString("0.#", CultureInfo.InvariantCulture));
        stagesPerVisit.value.Set(settings.stagesPerVisit.ToString(CultureInfo.InvariantCulture));
    }
}
