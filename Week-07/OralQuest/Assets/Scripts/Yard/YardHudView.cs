using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The instruction card, the filling bar and the "עשיתי" button (also the Space key).
/// Nothing counts down and nothing can fail.
/// </summary>
public class YardHudView : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private HebrewLabel title;
    [SerializeField] private HebrewLabel instruction;
    [SerializeField, Tooltip("The card with the bar.")] private GameObject progressCard;
    [SerializeField, Tooltip("Filled from right to left.")] private RectTransform barFill;
    [SerializeField] private HebrewLabel count;
    [SerializeField] private Button doneButton;

    [Header("Texts (Hebrew)")]
    [SerializeField] private string lipCoverText = "פותחים את הפה, וסוגרים כשהשפה העליונה מכסה את התחתונה";
    [SerializeField] private string lipsInOutText = "מגלגלים את השפתיים פנימה, ומשחררים החוצה";
    [SerializeField] private string jawSidesText = "מזיזים את הלסת לצד אחד, ואחר כך לצד השני, בנחת";
    [SerializeField] private string jawRightText = "מזיזים את הלסת ימינה, ונשארים כך בנחת";
    [SerializeField] private string jawLeftText = "מזיזים את הלסת שמאלה, ונשארים כך בנחת";
    [SerializeField] private string smilePuckerText = "מחייכים, ואחר כך מכווצים את השפתיים";
    [SerializeField] private string openCloseText = "פותחים את הפה, וסוגרים";
    [SerializeField] private string openPuckerText = "פותחים את הפה, ואחר כך מכווצים את השפתיים";
    [SerializeField] private string puckerText = "מכווצים את השפתיים כמו מזלף, ונשארים כך";
    [SerializeField] private string holdSmileText = "מחייכים חיוך רחב, ונשארים כך";
    [SerializeField] private string sowText = "מה נזרע? כל בחירה טובה";
    [SerializeField] private string designText = "איפה תרצו לקשט? נוגעים בעיגול, ובוחרים מה לשים שם";
    [SerializeField] private string mapTitle = "הגינה שלי";
    [SerializeField]
    private string mapText = "איפה עובדים עכשיו? נוגעים במקום";
    [SerializeField] private string giftText = "סיימתם את המשימות. עכשיו מתנה: לקשט את הגינה";
    [SerializeField, Tooltip("{0} = when the next visit opens.")]
    private string closedTextFormat = "סיימתם את המשימות. נתראה {0}";
    [SerializeField] private string walkingText = "הגנן בדרך. אפשר לנשום בנחת";
    [SerializeField] private string completedText = "איזה יופי. זה נעשה";
    [SerializeField] private string restTitle = "נחים בגינה";
    [SerializeField] private string restText = "איזה יום יפה";
    [SerializeField, Tooltip("{0} = done, {1} = what the therapist asked for.")]
    private string countFormat = "{0} מתוך {1}";

    private void OnEnable()
    {
        doneButton.onClick.AddListener(Report);
        session.PickingStarted += OnPickingStarted;
        session.VisitClosed += OnVisitClosed;
        session.WalkStarted += OnWalkStarted;
        session.StageStarted += OnStageStarted;
        session.ProgressChanged += OnProgressChanged;
        session.StageCompleted += OnStageCompleted;
        session.VisitFinished += OnVisitFinished;
    }

    private void OnDisable()
    {
        doneButton.onClick.RemoveListener(Report);
        session.PickingStarted -= OnPickingStarted;
        session.VisitClosed -= OnVisitClosed;
        session.WalkStarted -= OnWalkStarted;
        session.StageStarted -= OnStageStarted;
        session.ProgressChanged -= OnProgressChanged;
        session.StageCompleted -= OnStageCompleted;
        session.VisitFinished -= OnVisitFinished;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && doneButton.gameObject.activeInHierarchy)
            Report();
    }

    private void Report()
    {
        // A selected button would also react to the keyboard, and count twice.
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        session.ReportManual();
    }

    private void OnPickingStarted()
    {
        title.Set(mapTitle);
        instruction.Set(session.JobsDone >= session.JobsPerVisit ? giftText : mapText);
        progressCard.SetActive(false);
        doneButton.gameObject.SetActive(false);
    }

    private void OnVisitClosed()
    {
        title.Set(mapTitle);
        instruction.Set(string.Format(closedTextFormat, VisitSlot.NextText(System.DateTime.Now)));
        progressCard.SetActive(false);
        doneButton.gameObject.SetActive(false);
    }

    private void OnWalkStarted(GardeningStage stage)
    {
        title.Set(GardeningStageCatalog.TitleOf(stage));
        instruction.Set(walkingText);
        progressCard.SetActive(false);
        // The press skips the walk.
        doneButton.gameObject.SetActive(GardeningStageCatalog.MovementOf(stage) != StageMovement.Choice);
    }

    private void OnStageStarted(GardeningStage stage)
    {
        StageMovement movement = GardeningStageCatalog.MovementOf(stage);
        bool moving = movement != StageMovement.Choice;
        title.Set(GardeningStageCatalog.TitleOf(stage));
        instruction.Set(moving ? TextOf(movement) : stage == GardeningStage.Sow ? sowText : designText);
        progressCard.SetActive(moving);
        doneButton.gameObject.SetActive(moving);
        // Only repetitions are counted; a hold just fills.
        count.gameObject.SetActive(moving && !GardeningStageCatalog.IsHold(movement));
        ShowProgress(0f);
    }

    private void OnProgressChanged(float progress) => ShowProgress(progress);

    private void OnStageCompleted(GardeningStage stage)
    {
        instruction.Set(completedText);
        doneButton.gameObject.SetActive(false);
    }

    private void OnVisitFinished()
    {
        title.Set(restTitle);
        instruction.Set(restText);
        progressCard.SetActive(false);
        doneButton.gameObject.SetActive(false);
    }

    private void ShowProgress(float progress)
    {
        barFill.anchorMin = new Vector2(1f - Mathf.Clamp01(progress), 0f);
        if (count.gameObject.activeSelf)
            count.Set(string.Format(countFormat, session.RepetitionsDone, session.Settings.repetitions));
    }

    private string TextOf(StageMovement movement)
    {
        switch (movement)
        {
            case StageMovement.OpenLipCover: return lipCoverText;
            case StageMovement.LipsInOut: return lipsInOutText;
            case StageMovement.JawSideToSide: return jawSidesText;
            case StageMovement.JawRight: return jawRightText;
            case StageMovement.JawLeft: return jawLeftText;
            case StageMovement.SmilePucker: return smilePuckerText;
            case StageMovement.OpenClose: return openCloseText;
            case StageMovement.OpenPucker: return openPuckerText;
            case StageMovement.Pucker: return puckerText;
            default: return holdSmileText;
        }
    }
}
