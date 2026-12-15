using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nechama sits in the garden. She greets the patient when the garden opens, and touching her opens her
/// bubble again. The bubble has no timer: it stays until a button is touched or a job starts.
/// </summary>
public class YardNechamaView : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private YardWorldView world;
    [SerializeField] private Camera worldCamera;
    [SerializeField, Tooltip("Stands next to Nechama while the whole garden is shown.")]
    private Button visitButton;
    [SerializeField] private GameObject bubble;
    [SerializeField] private HebrewLabel words;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button storyButton;
    [SerializeField] private YardStoryView story;

    [Header("Her words (Hebrew). {0} = the greeting of the time of day.")]
    [SerializeField] private string welcomeFormat = "{0}! איזה כיף שבאתם. נוגעים במקום בגינה, ומתחילים.";
    [SerializeField] private string restingFormat = "{0}! סיימנו לעכשיו. רוצים לשבת איתי ולשמוע סיפור?";
    [SerializeField] private string visitText = "שבו איתי רגע. יש לי סיפור.";
    [SerializeField] private string morningText = "בוקר טוב";
    [SerializeField] private string noonText = "צהריים טובים";
    [SerializeField] private string eveningText = "ערב טוב";

    // Kept while the game runs, so coming back from a chapter does not greet again.
    private static string greeted;

    private readonly DailyRhythm rhythm = new DailyRhythm();

    private void Awake()
    {
        visitButton.onClick.AddListener(() => Say(visitText));
        closeButton.onClick.AddListener(Close);
        storyButton.onClick.AddListener(() =>
        {
            Close();
            story.Open();
        });
        visitButton.gameObject.SetActive(false);
        bubble.SetActive(false);
    }

    private void OnEnable()
    {
        session.PickingStarted += OnPickingStarted;
        session.VisitClosed += OnVisitClosed;
        session.WalkStarted += OnWalkStarted;
        session.VisitFinished += Close;
    }

    private void OnDisable()
    {
        session.PickingStarted -= OnPickingStarted;
        session.VisitClosed -= OnVisitClosed;
        session.WalkStarted -= OnWalkStarted;
        session.VisitFinished -= Close;
    }

    private void LateUpdate()
    {
        YardSession.Phase phase = session.Current;
        bool looking = world.IsOverview && !bubble.activeSelf && !story.IsOpen &&
                       (phase == YardSession.Phase.Picking || phase == YardSession.Phase.Closed ||
                        phase == YardSession.Phase.Finished);
        if (visitButton.gameObject.activeSelf != looking) visitButton.gameObject.SetActive(looking);
        if (!looking) return;
        Vector2 at = worldCamera.WorldToViewportPoint(world.NechamaPoint);
        var marker = (RectTransform)visitButton.transform;
        marker.anchorMin = marker.anchorMax = at;
        marker.anchoredPosition = Vector2.zero;
    }

    private void OnPickingStarted()
    {
        if (session.JobsDone == 0) Greet("open", welcomeFormat);
    }

    private void OnVisitClosed() => Greet("closed", restingFormat);

    private void OnWalkStarted(GardeningStage stage)
    {
        Close();
        story.Close();
    }

    private void Greet(string kind, string format)
    {
        string key = DailyVisitLog.DayKey(DateTime.Now) + session.Yard.visitSlot + kind;
        if (greeted == key) return;
        greeted = key;
        TimeOfDay time = rhythm.GetTimeOfDay(DateTime.Now);
        string hello = time == TimeOfDay.Morning ? morningText : time == TimeOfDay.Noon ? noonText : eveningText;
        Say(string.Format(format, hello));
    }

    private void Say(string text)
    {
        words.Set(text);
        bubble.SetActive(true);
    }

    private void Close() => bubble.SetActive(false);
}
