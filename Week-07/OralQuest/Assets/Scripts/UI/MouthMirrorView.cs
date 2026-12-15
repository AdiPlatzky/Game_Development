using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A cartoon face that does what the player's mouth does: opens, puckers, smiles, moves the jaw to a side and
/// rolls the lips. It never shows the real face. It only reads the detector's numbers and changes nothing in the exercise.
/// </summary>
public class MouthMirrorView : MonoBehaviour
{
    private const float AverageOfTwo = 0.5f;

    [SerializeField] private FaceLandmarkDetector detector;
    [SerializeField] private RepetitionThresholds repetitionThresholds = new RepetitionThresholds();
    [SerializeField] private HoldThresholds holdThresholds = new HoldThresholds();

    [Header("Parts")]
    [SerializeField] private RectTransform lips;
    [SerializeField] private RectTransform inner;
    [Tooltip("A lower half disc shown instead of the lips while smiling.")]
    [SerializeField] private RectTransform smile;
    [SerializeField, Tooltip("Moves sideways with the jaw, together with the mouth.")]
    private RectTransform chin;
    [SerializeField] private HebrewLabel label;
    [Tooltip("Ring around the card while a movement is recognized.")]
    [SerializeField] private Behaviour ring;

    [Header("Mouth sizes")]
    [SerializeField] private Vector2 restSize = new Vector2(56f, 16f);
    [SerializeField] private Vector2 openSize = new Vector2(56f, 72f);
    [SerializeField] private Vector2 puckerSize = new Vector2(34f, 34f);
    [SerializeField] private Vector2 smileSize = new Vector2(92f, 72f);
    [SerializeField, Min(0f)] private float lipWidth = 8f;
    [SerializeField] private Vector2 lipsInSize = new Vector2(44f, 5f);
    [SerializeField, Tooltip("How far down the mouth goes when the upper lip covers the lower one.")]
    private float lipCoverDrop = 9f;

    [Header("Jaw to a side")]
    [SerializeField] private ShapeThresholds shapeThresholds = new ShapeThresholds();
    [SerializeField, Min(0f), Tooltip("How far the chin and mouth move when the jaw is fully to a side.")]
    private float jawShift = 34f;
    [SerializeField, Tooltip("Tick if the drawn jaw moves to the opposite side of the player's jaw.")]
    private bool swapSides;
    [SerializeField, Min(1f), Tooltip("How quickly the drawn mouth follows the measurement.")]
    private float followSpeed = 12f;

    private MouthPoseClassifier classifier;
    private MouthPose? shown;
    private Vector2 lipsHome, smileHome, chinHome;

    private void Awake()
    {
        classifier = new MouthPoseClassifier(repetitionThresholds, holdThresholds, shapeThresholds);
        lipsHome = lips.anchoredPosition;
        smileHome = smile.anchoredPosition;
        chinHome = chin.anchoredPosition;
    }

    private void OnEnable() => shown = null;

    private void Update()
    {
        MouthSignal signal = Read();
        MouthPose pose = classifier.Classify(signal);
        if (pose != shown) Show(pose);
        Draw(signal, pose);
    }

    private MouthSignal Read()
    {
        if (detector == null || !detector.HasFace) return new MouthSignal();
        return new MouthSignal
        {
            hasFace = true,
            jawOpen = detector.JawOpen,
            pucker = detector.MouthPucker,
            smile = (detector.MouthSmileLeft + detector.MouthSmileRight) * AverageOfTwo,
            jawLeft = detector.JawLeft,
            jawRight = detector.JawRight,
            lipRoll = detector.LipRoll,
            lipCover = detector.LipCover,
        };
    }

    private void Show(MouthPose pose)
    {
        shown = pose;
        label.Set(MouthPoseClassifier.LabelOf(pose));
        ring.enabled = pose != MouthPose.NoFace && pose != MouthPose.Rest;
        bool smiling = pose == MouthPose.Smile;
        smile.gameObject.SetActive(smiling);
        lips.gameObject.SetActive(!smiling);
    }

    private void Draw(MouthSignal signal, MouthPose pose)
    {
        float follow = 1f - Mathf.Exp(-followSpeed * Time.unscaledDeltaTime);
        // Like a mirror: the player's right is drawn on the right of the screen.
        float side = (signal.jawRight - signal.jawLeft) * (swapSides ? -jawShift : jawShift);
        var sideways = new Vector2(side, 0f);
        float drop = pose == MouthPose.LipCover ? lipCoverDrop : 0f;
        chin.anchoredPosition = Vector2.Lerp(chin.anchoredPosition, chinHome + sideways, follow);
        lips.anchoredPosition = Vector2.Lerp(lips.anchoredPosition, lipsHome + sideways + Vector2.down * drop, follow);
        smile.anchoredPosition = Vector2.Lerp(smile.anchoredPosition, smileHome + sideways, follow);
        if (pose == MouthPose.Smile)
        {
            smile.sizeDelta = Vector2.Lerp(smile.sizeDelta, smileSize, follow);
            return;
        }

        // The values are all zero without a face, so the mouth goes back to rest by itself.
        Vector2 target = Vector2.Lerp(restSize, openSize, signal.jawOpen);
        target = Vector2.Lerp(target, puckerSize, signal.pucker * (1f - signal.jawOpen));
        if (pose == MouthPose.LipsIn) target = lipsInSize;
        lips.sizeDelta = Vector2.Lerp(lips.sizeDelta, target, follow);
        inner.sizeDelta = Vector2.Max(Vector2.zero, lips.sizeDelta - Vector2.one * (lipWidth * 2f));
    }
}
