using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The closing card of a visit, and the "הגינה שלי" button that shows the whole yard. While the
/// whole yard is shown the visit waits.
/// </summary>
public class YardClosingView : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private YardWorldView world;
    [SerializeField, Tooltip("Everything of the visit, hidden while the whole garden is shown.")]
    private GameObject playLayer;
    [SerializeField] private GameObject card;
    [SerializeField] private HebrewLabel summary;
    [SerializeField] private HebrewLabel gift;
    [SerializeField] private HebrewLabel next;
    [SerializeField, Tooltip("{0} = when the next visit opens.")] private string nextFormat = "נתראה {0}";
    [SerializeField] private Button seeGardenButton;
    [SerializeField] private Button overviewButton;
    [SerializeField] private HebrewLabel overviewLabel;

    [Header("Texts (Hebrew)")]
    [SerializeField] private string thanksText = "הגינה שלכם גדלה. תודה רבה.";
    [SerializeField, Tooltip("{0} = repetitions done in this visit.")]
    private string thanksWithCountFormat = "הגינה שלכם גדלה, ועשיתם {0} חזרות. תודה רבה.";
    [SerializeField] private string lettuceGift = "נחמה קטפה עלה חסה מהערוגה שלכם, ושמחה מאוד.";
    [SerializeField] private string flowerGift = "נחמה קטפה פרח מהערוגה שלכם, ושמחה מאוד.";
    [SerializeField] private string potsGift = "נחמה טעמה תות מהאדניות שלכם, ושמחה מאוד.";
    [SerializeField] private string earlyGift = "צופית מצאה מקום נעים בגינה שלכם.";
    [SerializeField] private string overviewText = "הגינה שלי";
    [SerializeField] private string backText = "חזרה";

    private int repetitions;
    private bool finished;
    private bool overview;

    private void Awake()
    {
        overviewButton.onClick.AddListener(() => ShowGarden(!overview));
        seeGardenButton.onClick.AddListener(() => ShowGarden(true));
        card.SetActive(false);
        overviewLabel.Set(overviewText);
    }

    private void OnEnable()
    {
        session.PickingStarted += HideOverviewButton;
        session.VisitClosed += HideOverviewButton;
        session.WalkStarted += ShowOverviewButton;
        session.StageStarted += OnStageStarted;
        session.StageCompleted += OnStageCompleted;
        session.VisitFinished += OnVisitFinished;
    }

    private void OnDisable()
    {
        session.PickingStarted -= HideOverviewButton;
        session.VisitClosed -= HideOverviewButton;
        session.WalkStarted -= ShowOverviewButton;
        session.StageStarted -= OnStageStarted;
        session.StageCompleted -= OnStageCompleted;
        session.VisitFinished -= OnVisitFinished;
    }

    private void Update()
    {
        // The card waits until the gardener has sat down.
        if (finished && !overview && !card.activeSelf && !world.IsGardenerWalking) card.SetActive(true);
    }

    // While choosing, the whole garden is already on the screen.
    private void HideOverviewButton() => overviewButton.gameObject.SetActive(false);

    private void ShowOverviewButton(GardeningStage stage) => overviewButton.gameObject.SetActive(true);

    // Decorating already shows the whole garden; leaving that view would hide the places to touch.
    private void OnStageStarted(GardeningStage stage)
    {
        if (stage == GardeningStage.Design) HideOverviewButton();
    }

    private void OnStageCompleted(GardeningStage stage) => repetitions += session.RepetitionsDone;

    private void OnVisitFinished()
    {
        finished = true;
        overviewButton.gameObject.SetActive(true);
        summary.Set(repetitions > 0 ? string.Format(thanksWithCountFormat, repetitions) : thanksText);
        gift.Set(Gift());
        next.Set(string.Format(nextFormat, VisitSlot.NextText(System.DateTime.Now)));
    }

    private string Gift()
    {
        GardenPlot plot = session.Yard.ActivePlot;
        if (plot.stagesDone <= (int)GardeningStage.Grow) return earlyGift;
        if (string.Equals(plot.bedType, YardKinds.Flowers, StringComparison.Ordinal)) return flowerGift;
        return string.Equals(plot.bedType, YardKinds.Pots, StringComparison.Ordinal) ? potsGift : lettuceGift;
    }

    private void ShowGarden(bool show)
    {
        overview = show;
        session.enabled = !show;
        playLayer.SetActive(!show);
        world.SetOverview(show);
        overviewLabel.Set(show ? backText : overviewText);
    }
}
