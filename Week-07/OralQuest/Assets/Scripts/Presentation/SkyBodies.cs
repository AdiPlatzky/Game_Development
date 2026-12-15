using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The sun, the moon and the stars of the garden sky. Where the sun stands follows the time of the visit
/// (morning low on the left, noon high, evening low on the right with the moon and stars out).
/// When a visit includes the sun chore the sun starts below the hills and rises, as the smile is held,
/// to its place for the time of day, where it stays.
/// </summary>
public class SkyBodies : MonoBehaviour
{
    [SerializeField] private Transform sun;
    [SerializeField, Tooltip("Soft glow behind the sun. It follows the sun.")]
    private Transform halo;
    [SerializeField] private Transform moon;
    [SerializeField] private GameObject stars;
    [SerializeField, Tooltip("Optional. Tells when the sun chore is part of the visit.")]
    private ChoreSession session;

    [Header("Where the sun stands (world)")]
    [SerializeField] private Vector3 morningSun = new Vector3(-2.0f, 3.1f, 12.5f);
    [SerializeField] private Vector3 noonSun = new Vector3(0.4f, 4.0f, 12.5f);
    [SerializeField] private Vector3 eveningSun = new Vector3(2.2f, 2.6f, 12.5f);
    [Tooltip("Behind the flower bed and the hills: nothing of the sun shows.")]
    [SerializeField] private Vector3 belowHorizon = new Vector3(0f, -0.5f, 12.5f);
    [SerializeField, Min(0f)] private float haloExtraDepth = 0.5f;
    [SerializeField, Min(0.05f), Tooltip("Progress units per second the sun follows its target.")]
    private float riseSpeed = 0.4f;

    private TimeOfDay time = TimeOfDay.Noon;
    private float rise = 1f;
    private float targetRise = 1f;
    private bool riseDecided;

    private void OnEnable()
    {
        if (session != null) session.VisitPlanned += OnVisitPlanned;
    }

    private void OnDisable()
    {
        if (session != null) session.VisitPlanned -= OnVisitPlanned;
    }

    // Rays around the sun, in the sun's own size (its radius is half a unit).
    private const int Rays = 12;
    private const float RayDistance = 1.14f, RayLength = 0.34f, RayWidth = 0.09f;

    private void Awake()
    {
        if (sun == null || !sun.TryGetComponent(out MeshFilter shape) || !sun.TryGetComponent(out MeshRenderer look)) return;
        for (int i = 0; i < Rays; i++)
        {
            var ray = new GameObject("Ray", typeof(MeshFilter), typeof(MeshRenderer)).transform;
            ray.SetParent(sun, false);
            ray.localRotation = Quaternion.Euler(0f, 0f, i * 360f / Rays);
            ray.localPosition = ray.localRotation * new Vector3(RayDistance, 0f, 0f);
            ray.localScale = new Vector3(RayLength, RayWidth, RayWidth);
            ray.GetComponent<MeshFilter>().sharedMesh = shape.sharedMesh;
            ray.GetComponent<MeshRenderer>().sharedMaterial = look.sharedMaterial;
        }
    }

    private void Start()
    {
        if (!riseDecided) SetRise(1f, true);
        Apply();
    }

    /// <summary>Chooses the sky for the time of day.</summary>
    public void ShowTime(TimeOfDay newTime)
    {
        time = newTime;
        bool night = time == TimeOfDay.Evening;
        if (moon != null) moon.gameObject.SetActive(night);
        if (stars != null) stars.SetActive(night);
        Apply();
    }

    /// <summary>How far the sun has risen from below the hills to its place, from 0 to 1.</summary>
    public void SetRise(float value) => SetRise(value, false);

    private void SetRise(float value, bool immediate)
    {
        riseDecided = true;
        targetRise = Mathf.Clamp01(value);
        if (immediate) rise = targetRise;
    }

    private void OnVisitPlanned(IReadOnlyList<ChoreDefinition> stages)
    {
        foreach (ChoreDefinition stage in stages)
        {
            if (stage.id != ChoreCatalog.SunId) continue;
            SetRise(0f, true);
            Apply();
            return;
        }
    }

    private void Update()
    {
        if (Mathf.Approximately(rise, targetRise)) return;
        rise = Mathf.MoveTowards(rise, targetRise, riseSpeed * Time.deltaTime);
        Apply();
    }

    private Vector3 PlaceFor(TimeOfDay t)
    {
        switch (t)
        {
            case TimeOfDay.Morning: return morningSun;
            case TimeOfDay.Noon: return noonSun;
            default: return eveningSun;
        }
    }

    private void Apply()
    {
        if (sun == null) return;
        Vector3 position = Vector3.Lerp(belowHorizon, PlaceFor(time), Mathf.SmoothStep(0f, 1f, rise));
        sun.position = position;
        if (halo != null) halo.position = position + Vector3.forward * haloExtraDepth;
    }
}
