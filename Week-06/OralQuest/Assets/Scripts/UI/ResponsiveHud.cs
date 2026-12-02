using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Switches the HUD between a portrait layout (phones, tablets held upright) and a landscape layout
/// (desktop browsers). In landscape the speech bubble and the instruction move to the free
/// side areas, so they never cover the garden bed where the game happens.
/// </summary>
public class ResponsiveHud : MonoBehaviour
{
    [Serializable]
    public struct Layout
    {
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        public Vector2 pivot;
        public Vector2 position;
        public Vector2 size;
        [Min(0.1f)] public float scale;
    }

    [Serializable]
    public class Entry
    {
        public RectTransform rect;
        public Layout portrait;
        public Layout landscape;
    }

    [SerializeField] private CanvasScaler scaler;
    [SerializeField] private Vector2 portraitReference = new Vector2(1080f, 1920f);
    [SerializeField] private Vector2 landscapeReference = new Vector2(1920f, 1080f);
    [Tooltip("Width divided by height at or above this value counts as landscape.")]
    [SerializeField, Min(0.1f)] private float landscapeAspect = 1f;

    /// <summary>Filled by the editor builder.</summary>
    public Entry[] entries = Array.Empty<Entry>();

    private int lastWidth, lastHeight;

    private void OnEnable() => Refresh();

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Refresh();
    }

    private void Refresh()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        Apply(lastHeight > 0 && (float)lastWidth / lastHeight >= landscapeAspect);
    }

    /// <summary>Applies one of the two layouts. Public so tests and tools can force one.</summary>
    public void Apply(bool landscape)
    {
        scaler.referenceResolution = landscape ? landscapeReference : portraitReference;
        foreach (Entry entry in entries)
        {
            Layout layout = landscape ? entry.landscape : entry.portrait;
            RectTransform rect = entry.rect;
            rect.anchorMin = layout.anchorMin;
            rect.anchorMax = layout.anchorMax;
            rect.pivot = layout.pivot;
            rect.anchoredPosition = layout.position;
            rect.sizeDelta = layout.size;
            rect.localScale = Vector3.one * layout.scale;
        }
    }

    /// <summary>Reads the current values of a rectangle as a layout.</summary>
    public static Layout Capture(RectTransform rect) => new Layout
    {
        anchorMin = rect.anchorMin,
        anchorMax = rect.anchorMax,
        pivot = rect.pivot,
        position = rect.anchoredPosition,
        size = rect.sizeDelta,
        scale = rect.localScale.x,
    };
}
