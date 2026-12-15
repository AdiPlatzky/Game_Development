using UnityEngine;

/// <summary>Recolors the dust and the background while a live event is active.</summary>
public class LiveEventTheme : MonoBehaviour
{
    [SerializeField] private LiveConfigLoader loader;
    [SerializeField] private DustSpawner dustSpawner;
    [SerializeField] private Camera gameCamera;
    [Tooltip("Off by default: the sky belongs to the time of day (see DayAtmosphere). The event then only recolors the dust.")]
    [SerializeField] private bool changeBackground = false;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private CameraClearFlags originalFlags;
    private Color originalBackground;

    private void Awake()
    {
        originalFlags = gameCamera.clearFlags;
        originalBackground = gameCamera.backgroundColor;
    }

    private void OnEnable()
    {
        loader.ActiveEventChanged += Apply;
        dustSpawner.DustSpawned += ApplyCurrent;
        ApplyCurrent();
    }

    private void OnDisable()
    {
        loader.ActiveEventChanged -= Apply;
        dustSpawner.DustSpawned -= ApplyCurrent;
    }

    private void ApplyCurrent() => Apply(loader.ActiveEvent);

    private void Apply(LiveEvent liveEvent)
    {
        if (changeBackground)
        {
            bool hasBackground = TryColor(liveEvent?.backgroundColor, out Color background);
            gameCamera.clearFlags = hasBackground ? CameraClearFlags.SolidColor : originalFlags;
            gameCamera.backgroundColor = hasBackground ? background : originalBackground;
        }

        MaterialPropertyBlock tint = null;
        if (TryColor(liveEvent?.dustColor, out Color dust))
        {
            tint = new MaterialPropertyBlock();
            tint.SetColor(BaseColor, dust);
        }
        foreach (GameObject item in dustSpawner.DustObjects)
        {
            if (item == null) continue;
            // A null block restores the original material.
            foreach (Renderer part in item.GetComponentsInChildren<Renderer>())
                part.SetPropertyBlock(tint);
        }
    }

    private static bool TryColor(string html, out Color color)
    {
        color = default;
        return !string.IsNullOrEmpty(html) && ColorUtility.TryParseHtmlString(html, out color);
    }
}
