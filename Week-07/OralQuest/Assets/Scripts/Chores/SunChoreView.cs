using UnityEngine;

/// <summary>
/// The sun chore: a warm sun rises slowly over the lawn while the smile is held and glows more and more.
/// It sits on the lawn, in front of the garden, because the sky is covered by the speech cards on a phone.
/// </summary>
public class SunChoreView : ChoreView
{
    private const string EmissionColor = "_EmissionColor";
    private const float HaloBehind = 1f;
    private static readonly Color FallbackEmission = new Color(1f, 0.85f, 0.3f);

    [SerializeField] private Material sunMaterial;
    [SerializeField] private Material haloMaterial;
    [Tooltip("When set, the chore raises the real sun of the sky (it stays there afterwards) instead of drawing a sun on the lawn.")]
    [SerializeField] private SkyBodies sky;
    [Header("Movement (local to this object)")]
    [Tooltip("Where the sun starts: low on the lawn.")]
    [SerializeField] private Vector3 startOffset = new Vector3(0f, -3.9f, 0f);
    [Tooltip("Where the sun ends: high above the lawn, just below the flower bed.")]
    [SerializeField] private Vector3 endOffset = new Vector3(0f, -2.7f, 0f);
    [Tooltip("Progress units per second the sun follows the real progress, so it always moves gently.")]
    [SerializeField, Min(0.05f)] private float followSpeed = 0.6f;
    [Header("Look")]
    [SerializeField, Min(0.1f)] private float sunDiameter = 1.7f;
    [SerializeField, Min(1f)] private float haloRatio = 1.8f;
    [Tooltip("The halo grows by this fraction while the sun rises.")]
    [SerializeField, Min(0f)] private float haloGrowth = 0.35f;
    [SerializeField, Min(0f)] private float minGlow = 0.3f;
    [SerializeField, Min(0f)] private float maxGlow = 1.6f;
    [Header("Soft light")]
    [SerializeField] private Color lightColor = new Color(1f, 0.9f, 0.6f);
    [SerializeField, Min(0f)] private float maxLightIntensity = 1.4f;
    [SerializeField, Min(0.1f)] private float lightRange = 9f;
    [Tooltip("How far in front of the sun (toward the camera) the light sits.")]
    [SerializeField, Min(0f)] private float lightDistance = 12f;

    private Transform rig;
    private Transform halo;
    private Material sunInstance;
    private Light softLight;
    private Color baseEmission;
    private float target;
    private float shown;

    protected override string ChoreId => ChoreCatalog.SunId;

    protected override void Build(Transform parent)
    {
        if (sky != null) return;
        rig = new GameObject("Sun rig").transform;
        rig.SetParent(parent, false);
        halo = Part(rig, PrimitiveType.Sphere, "Halo", new Vector3(0f, 0f, HaloBehind),
            Vector3.one * sunDiameter * haloRatio, haloMaterial).transform;
        GameObject sun = Part(rig, PrimitiveType.Sphere, "Sun", Vector3.zero, Vector3.one * sunDiameter, sunMaterial);
        sunInstance = sun.GetComponent<Renderer>().material;
        baseEmission = sunInstance.HasProperty(EmissionColor) ? sunInstance.GetColor(EmissionColor) : FallbackEmission;
        if (baseEmission.maxColorComponent <= 0f) baseEmission = FallbackEmission;

        var lightObject = new GameObject("Soft light");
        lightObject.transform.SetParent(rig, false);
        lightObject.transform.localPosition = new Vector3(0f, 0f, -lightDistance);
        softLight = lightObject.AddComponent<Light>();
        softLight.type = LightType.Point;
        softLight.color = lightColor;
        softLight.range = lightRange;
        softLight.shadows = LightShadows.None;
    }

    protected override void OnShown()
    {
        if (sky != null) return;
        target = 0f;
        shown = 0f;
        Apply();
    }

    protected override void OnProgress(float progress)
    {
        if (sky != null) sky.SetRise(progress);
        else target = Mathf.Clamp01(progress);
    }

    private void Update()
    {
        if (sky != null || !IsShown) return;
        shown = Mathf.MoveTowards(shown, target, followSpeed * Time.deltaTime);
        Apply();
    }

    private void Apply()
    {
        float eased = Mathf.SmoothStep(0f, 1f, shown);
        rig.localPosition = Vector3.Lerp(startOffset, endOffset, eased);
        halo.localScale = Vector3.one * sunDiameter * haloRatio * (1f + haloGrowth * shown);
        sunInstance.SetColor(EmissionColor, baseEmission * Mathf.Lerp(minGlow, maxGlow, shown));
        softLight.intensity = maxLightIntensity * shown;
    }

    private void OnDestroy()
    {
        if (sunInstance != null) Destroy(sunInstance);
    }
}
