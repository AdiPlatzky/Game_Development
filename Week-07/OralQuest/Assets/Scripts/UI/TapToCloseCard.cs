using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// A speech card that stays until it is touched, so the reader sets the pace. The next sentence brings
/// it back.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class TapToCloseCard : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private HebrewLabel label;

    private CanvasGroup group;

    private void Awake() => group = GetComponent<CanvasGroup>();

    private void OnEnable()
    {
        if (label != null) label.Changed += Show;
        Show();
    }

    private void OnDisable()
    {
        if (label != null) label.Changed -= Show;
    }

    public void OnPointerClick(PointerEventData eventData) => SetShown(false);

    private void Show() => SetShown(true);

    private void SetShown(bool shown)
    {
        group.alpha = shown ? 1f : 0f;
        // A closed card must not block what is behind it.
        group.blocksRaycasts = shown;
    }
}
