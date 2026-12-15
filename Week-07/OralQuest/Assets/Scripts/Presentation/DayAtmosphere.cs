using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// The light of the garden follows the clock (morning, noon, evening) and a small line tells which
/// visit of the day this is. After enough visits the evening lantern glows. There is no timer and
/// nothing negative: a day with fewer visits just leaves the lantern dark.
/// </summary>
public class DayAtmosphere : MonoBehaviour
{
    /// <summary>How the garden looks at one part of the day.</summary>
    [Serializable]
    public class Look
    {
        public Color background = Color.white;
        public Color lightColor = Color.white;
        [Min(0f)] public float lightIntensity = 1f;
        public Color ambient = Color.gray;
    }

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private Camera gameCamera;
    [SerializeField] private Light sun;
    [SerializeField, Tooltip("Optional. The sun, moon and stars in the sky follow the time of day.")]
    private SkyBodies sky;
    [SerializeField] private GardenBuildKeeper keeper;
    [SerializeField] private HebrewLabel visitLine;
    [SerializeField, Tooltip("The glowing part of the evening lantern.")]
    private Renderer lanternGlow;
    [SerializeField, Tooltip("Optional light that shines from the lantern.")]
    private Light lanternLight;

    [Header("Rhythm")]
    [SerializeField, Min(1), Tooltip("Visits in one day that light the lantern.")]
    private int visitsPerDay = DailyRhythm.DefaultVisitsPerDay;

    [Header("Light of the day")]
    [SerializeField] private Look morning = new Look
    {
        background = new Color(1f, 0.95f, 0.7f),
        lightColor = new Color(1f, 0.95f, 0.78f),
        lightIntensity = 1.05f,
        ambient = new Color(0.78f, 0.76f, 0.62f),
    };
    [SerializeField] private Look noon = new Look
    {
        background = new Color(0.74f, 0.9f, 0.96f),
        lightColor = new Color(1f, 0.97f, 0.9f),
        lightIntensity = 1.25f,
        ambient = new Color(0.72f, 0.78f, 0.8f),
    };
    [SerializeField] private Look evening = new Look
    {
        background = new Color(0.33f, 0.31f, 0.58f),
        lightColor = new Color(1f, 0.72f, 0.5f),
        lightIntensity = 0.8f,
        ambient = new Color(0.5f, 0.46f, 0.62f),
    };

    [Header("Lantern")]
    [SerializeField] private Color lanternLitColor = new Color(1f, 0.85f, 0.45f);
    [SerializeField, Min(0f)] private float lanternLitEmission = 2.2f;
    [SerializeField] private Color lanternUnlitColor = new Color(0.55f, 0.5f, 0.42f);
    [SerializeField, Min(0f)] private float lanternLightIntensity = 2f;

    [Header("Texts (Hebrew)")]
    [SerializeField, Tooltip("{0} = the visit that is now, {1} = visits per day.")]
    private string visitFormat = "ביקור {0} מתוך {1} היום";
    [SerializeField, Tooltip("When there were already enough visits today. {0} = the visit that is now.")]
    private string extraVisitFormat = "ביקור {0} היום, תמיד כיף לחזור";
    [SerializeField, Tooltip("After a visit. {0} = visits done today, {1} = visits per day.")]
    private string doneFormat = "הושלמו {0} מתוך {1} ביקורים היום";
    [SerializeField] private string lanternLitText = "הפנס דולק הערב";

    private readonly DailyRhythm rhythm = new DailyRhythm();
    private MaterialPropertyBlock lanternBlock;

    private void Awake()
    {
        rhythm.VisitsPerDay = visitsPerDay;
    }

    private void OnEnable() => keeper.VisitRecorded += OnVisitRecorded;

    private void OnDisable() => keeper.VisitRecorded -= OnVisitRecorded;

    private void Start()
    {
        DateTime now = DateTime.Now;
        TimeOfDay time = rhythm.GetTimeOfDay(now);
        ApplyLook(LookFor(time));
        if (sky != null) sky.ShowTime(time);

        int visitsToday = DailyVisitStore.VisitsToday(now);
        ShowLantern(rhythm.LanternLit(visitsToday));
        // The visit that is starting now is the next one.
        int current = visitsToday + 1;
        visitLine.Set(visitsToday < rhythm.VisitsPerDay
            ? string.Format(visitFormat, current, rhythm.VisitsPerDay)
            : string.Format(extraVisitFormat, current));
    }

    private void OnVisitRecorded(int visitsToday)
    {
        bool lit = rhythm.LanternLit(visitsToday);
        ShowLantern(lit);
        visitLine.Set(lit
            ? lanternLitText
            : string.Format(doneFormat, visitsToday, rhythm.VisitsPerDay));
    }

    private Look LookFor(TimeOfDay time)
    {
        switch (time)
        {
            case TimeOfDay.Morning: return morning;
            case TimeOfDay.Noon: return noon;
            default: return evening;
        }
    }

    private void ApplyLook(Look look)
    {
        if (gameCamera != null) gameCamera.backgroundColor = look.background;
        if (sun != null)
        {
            sun.color = look.lightColor;
            sun.intensity = look.lightIntensity;
        }
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
    }

    private void ShowLantern(bool lit)
    {
        if (lanternGlow != null)
        {
            lanternBlock ??= new MaterialPropertyBlock();
            Color color = lit ? lanternLitColor : lanternUnlitColor;
            lanternBlock.SetColor(BaseColorId, color);
            lanternBlock.SetColor(EmissionColorId, lit ? lanternLitColor * lanternLitEmission : Color.black);
            lanternGlow.SetPropertyBlock(lanternBlock);
        }
        if (lanternLight != null)
        {
            lanternLight.color = lanternLitColor;
            lanternLight.intensity = lit ? lanternLightIntensity : 0f;
            lanternLight.enabled = lit;
        }
    }
}
