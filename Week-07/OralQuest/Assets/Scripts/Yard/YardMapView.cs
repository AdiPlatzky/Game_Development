using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The garden as a map: a marker on every place that has something to do. A warm marker waits for care,
/// a light one is only there for whoever feels like it. Touching a marker sends the gardener there.
/// </summary>
public class YardMapView : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private YardWorldView world;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private GameObject layer;
    [SerializeField, Tooltip("The three beds, then the other places in the order of YardArea.")]
    private Button[] markers = new Button[0];
    [SerializeField, Tooltip("\"Enough for now\", offered after the first job.")]
    private Button endButton;
    [SerializeField, Tooltip("Hidden while choosing, so it does not cover the garden.")]
    private GameObject mirror;
    [SerializeField] private Color neededColor = new Color(1f, 0.87f, 0.45f);
    [SerializeField] private Color optionalColor = new Color(1f, 1f, 1f, 0.92f);

    public static int MarkerCount => YardSave.PlotCount + System.Enum.GetValues(typeof(YardArea)).Length - 1;

    private readonly YardJob?[] shown = new YardJob?[MarkerCount];

    private void Awake()
    {
        for (int i = 0; i < markers.Length; i++)
        {
            int index = i;
            markers[i].onClick.AddListener(() =>
            {
                if (shown[index].HasValue) session.ChooseJob(shown[index].Value);
            });
        }
        endButton.onClick.AddListener(session.EndVisit);
        layer.SetActive(false);
        endButton.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        session.PickingStarted += Show;
        session.WalkStarted += OnWalkStarted;
        session.VisitFinished += Hide;
        session.VisitClosed += OnVisitClosed;
    }

    private void OnDisable()
    {
        session.PickingStarted -= Show;
        session.WalkStarted -= OnWalkStarted;
        session.VisitFinished -= Hide;
        session.VisitClosed -= OnVisitClosed;
    }

    private void LateUpdate()
    {
        if (!layer.activeSelf) return;
        for (int i = 0; i < markers.Length; i++)
        {
            if (!shown[i].HasValue) continue;
            // Anchored by its share of the screen, so it holds for any screen size and canvas mode.
            Vector2 at = worldCamera.WorldToViewportPoint(world.JobPoint(shown[i].Value));
            var marker = (RectTransform)markers[i].transform;
            marker.anchorMin = marker.anchorMax = at;
            marker.anchoredPosition = Vector2.zero;
        }
    }

    private void Show()
    {
        Array.Clear(shown, 0, shown.Length);
        foreach (YardJob job in session.Jobs) shown[IndexOf(job)] = job;
        for (int i = 0; i < markers.Length; i++)
        {
            markers[i].gameObject.SetActive(shown[i].HasValue);
            if (!shown[i].HasValue) continue;
            YardJob job = shown[i].Value;
            markers[i].targetGraphic.color = job.needed ? neededColor : optionalColor;
            markers[i].GetComponentInChildren<HebrewLabel>().Set(VerbOf(job.stage));
        }
        layer.SetActive(true);
        endButton.gameObject.SetActive(session.JobsDone > 0);
        if (mirror != null) mirror.SetActive(false);
    }

    private void Hide()
    {
        layer.SetActive(false);
        endButton.gameObject.SetActive(false);
        if (mirror != null) mirror.SetActive(true);
    }

    private void OnWalkStarted(GardeningStage stage) => Hide();

    // Nothing to choose, only the garden to look at.
    private void OnVisitClosed()
    {
        Hide();
        if (mirror != null) mirror.SetActive(false);
    }

    private static int IndexOf(YardJob job)
    {
        return job.area == YardArea.Bed ? job.plot : YardSave.PlotCount + (int)job.area - 1;
    }

    private static string VerbOf(GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Soil: return "להכין אדמה";
            case GardeningStage.Holes: return "לעשות חורים";
            case GardeningStage.Sow: return "לזרוע";
            case GardeningStage.Water: return "להשקות";
            case GardeningStage.Grow: return "להצמיח";
            case GardeningStage.Prune: return "לגזום עצים";
            case GardeningStage.Sweep: return "לטאטא עלים";
            case GardeningStage.Firm: return "להדק אדמה";
            case GardeningStage.TreeRight: return "העץ הימני";
            case GardeningStage.TreeLeft: return "העץ השמאלי";
            case GardeningStage.Whistle: return "לשרוק לצופית";
            case GardeningStage.FeedDuck: return "להאכיל ברווז";
            default: return "מתנה: לקשט";
        }
    }
}
