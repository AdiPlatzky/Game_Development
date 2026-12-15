using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tzufit shows a new player where to look: the written instruction, the drawn face and the bar that
/// fills. It moves on and disappears by itself, with nothing to press, and the exercise goes on meanwhile.
/// It opens by itself in the first exercise, and again from the "איפה מסתכלים" button.
/// </summary>
public class YardGuideView : MonoBehaviour
{
    private const string SeenKey = "oralquest.yard.guide";

    [SerializeField] private YardSession session;
    [SerializeField, Tooltip("The bubble, the arrow and the bird; hidden between steps.")]
    private RectTransform layer;
    [SerializeField] private RectTransform bubble;
    [SerializeField] private HebrewLabel words;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private RectTransform bird;
    [SerializeField] private Button askButton;

    [Header("What is pointed at, in order")]
    [SerializeField] private RectTransform instructionCard;
    [SerializeField] private RectTransform mirror;
    [SerializeField] private RectTransform progressCard;

    [SerializeField] private string[] texts =
    {
        "כאן כתוב מה עושים עכשיו",
        "כאן רואים את הפה שלך, ומה הוא עושה",
        "כשהתנועה נקלטת, הפס כאן מתמלא",
    };

    [SerializeField, Min(1f)] private float secondsPerStep = 5f;
    [SerializeField] private float arrowGap = 60f;
    [SerializeField] private float bubbleGap = 130f;
    [SerializeField] private float bobHeight = 12f;
    [SerializeField] private float bobSpeed = 4f;

    private readonly Vector3[] corners = new Vector3[4];
    private int step = -1;
    private float stepEnds;
    private Vector2 birdAt;

    private enum Side { Below, Right, Above }

    private void Awake()
    {
        askButton.onClick.AddListener(Open);
        layer.gameObject.SetActive(false);
        askButton.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        session.StageStarted += OnStageStarted;
        session.StageCompleted += OnStageCompleted;
        session.PickingStarted += Leave;
        session.VisitFinished += Leave;
        session.VisitClosed += Leave;
    }

    private void OnDisable()
    {
        session.StageStarted -= OnStageStarted;
        session.StageCompleted -= OnStageCompleted;
        session.PickingStarted -= Leave;
        session.VisitFinished -= Leave;
        session.VisitClosed -= Leave;
    }

    private void OnStageStarted(GardeningStage stage)
    {
        bool moving = GardeningStageCatalog.MovementOf(stage) != StageMovement.Choice;
        askButton.gameObject.SetActive(moving);
        if (moving && PlayerPrefs.GetInt(SeenKey, 0) == 0) Open();
    }

    private void OnStageCompleted(GardeningStage stage) => Leave();

    private void Open()
    {
        step = 0;
        stepEnds = Time.unscaledTime + secondsPerStep;
        layer.gameObject.SetActive(true);
        Show();
    }

    private void Next()
    {
        step++;
        stepEnds = Time.unscaledTime + secondsPerStep;
        if (step < texts.Length)
        {
            Show();
            return;
        }
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        Close();
    }

    private void Close()
    {
        step = -1;
        layer.gameObject.SetActive(false);
    }

    private void Leave()
    {
        Close();
        askButton.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (step >= 0 && Time.unscaledTime >= stepEnds) Next();
        if (step < 0) return;
        // Placed every frame: the screen may be turned while the guide is open.
        Show();
        bird.anchoredPosition = birdAt + Vector2.up * (Mathf.Sin(Time.unscaledTime * bobSpeed) * bobHeight);
    }

    private void Show()
    {
        words.Set(texts[step]);
        RectTransform target = step == 0 ? instructionCard : step == 1 ? mirror : progressCard;
        Side side = step == 0 ? Side.Below : step == 1 ? Side.Right : Side.Above;

        // The cards are smaller on a wide screen; the guide follows them.
        float scale = instructionCard.localScale.x;
        bubble.localScale = arrow.localScale = bird.localScale = Vector3.one * scale;

        target.GetWorldCorners(corners);
        Vector2 min = layer.InverseTransformPoint(corners[0]);
        Vector2 max = layer.InverseTransformPoint(corners[2]);
        Vector2 middle = (min + max) * 0.5f;

        Vector2 away, edge;
        float angle, half;
        if (side == Side.Below)
        {
            away = Vector2.down;
            edge = new Vector2(middle.x, min.y);
            angle = 0f;
            half = bubble.rect.height * 0.5f;
        }
        else if (side == Side.Right)
        {
            away = Vector2.right;
            edge = new Vector2(max.x, middle.y);
            angle = 90f;
            half = bubble.rect.width * 0.5f;
        }
        else
        {
            away = Vector2.up;
            edge = new Vector2(middle.x, max.y);
            angle = 180f;
            half = bubble.rect.height * 0.5f;
        }

        // The arrow is drawn pointing up.
        arrow.localRotation = Quaternion.Euler(0f, 0f, angle);
        arrow.anchoredPosition = edge + away * (arrowGap * scale);
        Vector2 at = edge + away * ((bubbleGap + half) * scale);

        // The bubble stays inside the screen.
        Rect screen = layer.rect;
        Vector2 size = bubble.rect.size * (0.5f * scale);
        at.x = Mathf.Clamp(at.x, screen.xMin + size.x, screen.xMax - size.x);
        at.y = Mathf.Clamp(at.y, screen.yMin + size.y, screen.yMax - size.y);
        bubble.anchoredPosition = at;
        birdAt = at + new Vector2(size.x - 100f * scale, size.y);
    }
}
