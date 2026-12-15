using UnityEngine;

/// <summary>
/// The chicks chore: a nest with three chicks. Their beaks open wider as the jaw opens, and berries
/// appear in the nest while the open mouth is held (no numbers, just the nest filling up).
/// </summary>
public class ChicksChoreView : ChoreView
{
    private const int ChickCount = 3;
    private const float ChickSpacing = 0.75f;
    private const int NestRimPieces = 9;
    private const float Half = 0.5f;
    private const float BerryZ = -0.5f;
    private const float MinOpenThreshold = 0.05f;

    [SerializeField] private FaceLandmarkDetector faceDetector;
    [SerializeField] private Material nestMaterial;
    [SerializeField] private Material chickMaterial;
    [SerializeField] private Material beakMaterial;
    [SerializeField] private Material mouthMaterial;
    [SerializeField] private Material eyeMaterial;
    [SerializeField] private Material berryMaterial;
    [Header("Look")]
    [Tooltip("Gap between the two halves of a beak when it is closed and when it is fully open.")]
    [SerializeField, Min(0f)] private float closedBeakGap = 0.02f;
    [SerializeField, Min(0f)] private float openBeakGap = 0.22f;
    [Tooltip("How fast a beak follows the jaw (1 = about a second).")]
    [SerializeField, Min(0.1f)] private float beakFollowSpeed = 8f;
    [Tooltip("Berry places in the nest. They fill up while the mouth is held open.")]
    [SerializeField, Min(1)] private int berryCount = 8;
    [SerializeField, Min(0.05f)] private float berrySize = 0.17f;
    [SerializeField, Min(0.1f)] private float berryGrowSpeed = 4f;

    private readonly Transform[] upperBeaks = new Transform[ChickCount];
    private readonly Transform[] lowerBeaks = new Transform[ChickCount];
    private readonly Transform[] mouths = new Transform[ChickCount];
    private readonly float[] openness = new float[ChickCount];
    private Transform[] berries;
    private float progress;

    protected override string ChoreId => ChoreCatalog.ChicksId;

    protected override void Build(Transform parent)
    {
        Part(parent, PrimitiveType.Sphere, "Nest", new Vector3(0f, -0.1f, 0.1f), new Vector3(2.5f, 0.75f, 0.9f), nestMaterial);
        for (int i = 0; i < NestRimPieces; i++)
        {
            float t = i / (NestRimPieces - 1f);
            float x = Mathf.Lerp(-1.2f, 1.2f, t);
            float y = -0.32f + Mathf.Sin(t * Mathf.PI) * 0.12f;
            Part(parent, PrimitiveType.Sphere, "Twig " + i, new Vector3(x, y, -0.3f), new Vector3(0.42f, 0.14f, 0.2f),
                nestMaterial, (i % 2 == 0 ? 1f : -1f) * 12f);
        }

        for (int i = 0; i < ChickCount; i++)
        {
            float x = (i - (ChickCount - 1) * Half) * ChickSpacing;
            BuildChick(parent, i, x);
        }

        berries = new Transform[berryCount];
        for (int i = 0; i < berryCount; i++)
        {
            float t = berryCount == 1 ? 0.5f : i / (berryCount - 1f);
            float x = Mathf.Lerp(-1.0f, 1.0f, t);
            float y = -0.18f + Mathf.Sin(t * Mathf.PI) * 0.06f;
            berries[i] = Part(parent, PrimitiveType.Sphere, "Berry " + i, new Vector3(x, y, BerryZ),
                Vector3.one * berrySize, berryMaterial).transform;
            berries[i].localScale = Vector3.zero;
        }
    }

    private void BuildChick(Transform parent, int index, float x)
    {
        Transform chick = new GameObject("Chick " + index).transform;
        chick.SetParent(parent, false);
        chick.localPosition = new Vector3(x, 0.15f, 0f);

        Part(chick, PrimitiveType.Sphere, "Body", new Vector3(0f, 0.05f, 0f), new Vector3(0.62f, 0.55f, 0.5f), chickMaterial);
        Part(chick, PrimitiveType.Sphere, "Head", new Vector3(0f, 0.5f, 0f), new Vector3(0.52f, 0.5f, 0.5f), chickMaterial);
        Part(chick, PrimitiveType.Sphere, "Eye L", new Vector3(-0.13f, 0.62f, -0.23f), Vector3.one * 0.07f, eyeMaterial);
        Part(chick, PrimitiveType.Sphere, "Eye R", new Vector3(0.13f, 0.62f, -0.23f), Vector3.one * 0.07f, eyeMaterial);
        mouths[index] = Part(chick, PrimitiveType.Sphere, "Mouth", new Vector3(0f, 0.46f, -0.24f),
            new Vector3(0.2f, closedBeakGap, 0.05f), mouthMaterial).transform;
        upperBeaks[index] = Part(chick, PrimitiveType.Sphere, "Beak top", new Vector3(0f, 0.48f, -0.25f),
            new Vector3(0.28f, 0.09f, 0.12f), beakMaterial).transform;
        lowerBeaks[index] = Part(chick, PrimitiveType.Sphere, "Beak bottom", new Vector3(0f, 0.44f, -0.25f),
            new Vector3(0.24f, 0.08f, 0.12f), beakMaterial).transform;
    }

    protected override void OnShown()
    {
        progress = 0f;
        for (int i = 0; i < ChickCount; i++) openness[i] = 0f;
        Apply(0f);
    }

    protected override void OnProgress(float value) => progress = Mathf.Clamp01(value);

    private void Update()
    {
        if (!IsShown) return;
        float dt = Time.deltaTime;
        Apply(dt);
        UpdateBerries(dt);
    }

    private void Apply(float deltaSeconds)
    {
        float jaw = faceDetector != null ? faceDetector.JawOpen : 0f;
        float full = Session != null ? Mathf.Max(MinOpenThreshold, Session.OpenJawThreshold) : 1f;
        float wanted = Mathf.Clamp01(jaw / full);
        float blend = Mathf.Clamp01(beakFollowSpeed * deltaSeconds);
        for (int i = 0; i < ChickCount; i++)
        {
            openness[i] = Mathf.Lerp(openness[i], wanted, blend);
            float gap = Mathf.Lerp(closedBeakGap, openBeakGap, openness[i]);
            Vector3 top = upperBeaks[i].localPosition;
            Vector3 bottom = lowerBeaks[i].localPosition;
            top.y = mouths[i].localPosition.y + gap * Half + upperBeaks[i].localScale.y * Half;
            bottom.y = mouths[i].localPosition.y - gap * Half - lowerBeaks[i].localScale.y * Half;
            upperBeaks[i].localPosition = top;
            lowerBeaks[i].localPosition = bottom;
            Vector3 mouthScale = mouths[i].localScale;
            mouthScale.y = Mathf.Max(gap, closedBeakGap);
            mouths[i].localScale = mouthScale;
        }
    }

    private void UpdateBerries(float deltaSeconds)
    {
        if (berries == null) return;
        int visible = Mathf.RoundToInt(progress * berries.Length);
        for (int i = 0; i < berries.Length; i++)
        {
            Vector3 goal = i < visible ? Vector3.one * berrySize : Vector3.zero;
            berries[i].localScale = Vector3.MoveTowards(berries[i].localScale, goal, berryGrowSpeed * deltaSeconds * berrySize);
        }
    }
}
