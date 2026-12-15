using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The two choices of the patient: what to sow, and how to design the yard (a path, and one item on a
/// free place). The buttons are built in the scene; this only shows them and passes on the choice.
/// </summary>
public class YardChoiceView : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private YardWorldView world;
    [SerializeField] private Camera worldCamera;

    [Header("Sow")]
    [SerializeField] private GameObject sowPanel;
    [SerializeField, Tooltip("Same order as YardKinds.Beds.")] private Button[] bedButtons = new Button[0];

    [Header("Design")]
    [SerializeField] private GameObject designPanel;
    [SerializeField, Tooltip("Same order as YardKinds.Paths.")] private Button[] pathButtons = new Button[0];
    [SerializeField, Tooltip("Same order as YardKinds.Items.")] private Button[] itemButtons = new Button[0];
    [SerializeField] private Button finishButton;
    [SerializeField] private GameObject spotLayer;
    [SerializeField, Tooltip("One for every place in the yard.")] private Button[] spotButtons = new Button[0];
    [SerializeField] private Color chosenColor = new Color(0.78f, 0.93f, 0.66f);
    [SerializeField] private Color plainColor = Color.white;
    [SerializeField, Tooltip("The line of the step card; it says what is still to be chosen.")]
    private HebrewLabel instruction;
    [SerializeField, Tooltip("Hidden while decorating, so it does not cover the garden.")]
    private GameObject mirror;
    [SerializeField] private string nowSpotText = "יופי. עכשיו נוגעים בעיגול בגינה, איפה לשים";
    [SerializeField] private string nowItemText = "מקום טוב. עכשיו בוחרים למטה מה לשים שם";
    [SerializeField, Tooltip("How much the circles breathe while they wait to be touched.")]
    private float pulseAmount = 0.1f;
    [SerializeField, Min(0f)] private float pulsesPerSecond = 0.8f;

    private string chosenPath;
    private string chosenItem;
    private int chosenSpot = NoSpot;
    private const int NoSpot = -1;

    private void Awake()
    {
        for (int i = 0; i < bedButtons.Length; i++)
        {
            string bed = YardKinds.Beds[i];
            bedButtons[i].onClick.AddListener(() => session.ChooseBed(bed));
        }
        for (int i = 0; i < pathButtons.Length; i++)
        {
            int index = i;
            pathButtons[i].onClick.AddListener(() => ChoosePath(index));
        }
        for (int i = 0; i < itemButtons.Length; i++)
        {
            int index = i;
            itemButtons[i].onClick.AddListener(() => ChooseItem(index));
        }
        for (int i = 0; i < spotButtons.Length; i++)
        {
            int spot = i;
            spotButtons[i].onClick.AddListener(() => ChooseSpot(spot));
        }
        finishButton.onClick.AddListener(() => session.ChooseDesign(chosenPath, null, NoSpot));
        HideAll();
    }

    private void OnEnable()
    {
        session.WalkStarted += OnLeaveChoice;
        session.StageStarted += OnStageStarted;
        session.StageCompleted += OnLeaveChoice;
        session.VisitFinished += HideAll;
    }

    private void OnDisable()
    {
        session.WalkStarted -= OnLeaveChoice;
        session.StageStarted -= OnStageStarted;
        session.StageCompleted -= OnLeaveChoice;
        session.VisitFinished -= HideAll;
    }

    private void LateUpdate()
    {
        if (!designPanel.activeInHierarchy) return;
        for (int i = 0; i < spotButtons.Length; i++)
        {
            bool free = session.Yard.ItemAt(i) == null;
            spotButtons[i].gameObject.SetActive(free);
            if (!free) continue;
            // Anchored by its share of the screen, so it holds for any screen size and canvas mode.
            Vector2 at = worldCamera.WorldToViewportPoint(world.SpotPosition(i));
            var spot = (RectTransform)spotButtons[i].transform;
            spot.anchorMin = spot.anchorMax = at;
            spot.anchoredPosition = Vector2.zero;
            // With a thing in hand, the circles ask to be touched.
            float pulse = chosenItem != null ? pulseAmount * Mathf.Sin(Time.time * pulsesPerSecond * Mathf.PI * 2f) : 0f;
            spot.localScale = Vector3.one * (1f + pulse);
        }
    }

    private void OnStageStarted(GardeningStage stage)
    {
        HideAll();
        if (stage == GardeningStage.Sow) sowPanel.SetActive(true);
        if (stage != GardeningStage.Design) return;
        chosenPath = null;
        chosenItem = null;
        chosenSpot = NoSpot;
        Mark(spotButtons, NoSpot);
        // The whole garden, so the patient points at the very place they want.
        world.ShowForDecorating();
        if (mirror != null) mirror.SetActive(false);
        Mark(pathButtons, -1);
        Mark(itemButtons, -1);
        designPanel.SetActive(true);
        spotLayer.SetActive(true);
    }

    private void OnLeaveChoice(GardeningStage stage) => HideAll();

    private void HideAll()
    {
        sowPanel.SetActive(false);
        designPanel.SetActive(false);
        spotLayer.SetActive(false);
        foreach (Button spot in spotButtons) spot.gameObject.SetActive(false);
    }

    private void ChoosePath(int index)
    {
        chosenPath = YardKinds.Paths[index];
        Mark(pathButtons, index);
        world.PreviewPath(chosenPath);
    }

    // The place and the thing may be chosen in either order; the second choice puts it there.
    private void ChooseSpot(int spot)
    {
        chosenSpot = spot;
        Mark(spotButtons, spot);
        if (chosenItem == null) instruction.Set(nowItemText);
        PlaceWhenBothChosen();
    }

    private void ChooseItem(int index)
    {
        chosenItem = YardKinds.Items[index];
        Mark(itemButtons, index);
        if (chosenSpot == NoSpot) instruction.Set(nowSpotText);
        PlaceWhenBothChosen();
    }

    private void PlaceWhenBothChosen()
    {
        if (chosenItem != null && chosenSpot != NoSpot) session.ChooseDesign(chosenPath, chosenItem, chosenSpot);
    }

    private void Mark(Button[] buttons, int chosen)
    {
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].targetGraphic.color = i == chosen ? chosenColor : plainColor;
    }
}
