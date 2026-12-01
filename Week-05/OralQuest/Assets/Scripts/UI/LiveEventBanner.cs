using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the title and message of the active live event.</summary>
public class LiveEventBanner : MonoBehaviour
{
    [SerializeField] private LiveConfigLoader loader;
    [SerializeField] private GameObject banner;
    [SerializeField] private Text titleText;
    [SerializeField] private Text messageText;

    private void OnEnable()
    {
        if (loader == null) return;
        loader.ActiveEventChanged += Show;
        Show(loader.ActiveEvent);
    }

    private void OnDisable()
    {
        if (loader != null) loader.ActiveEventChanged -= Show;
    }

    private void Show(LiveEvent liveEvent)
    {
        banner.SetActive(liveEvent != null);
        if (liveEvent == null) return;
        titleText.text = HebrewText.Display(liveEvent.title);
        messageText.text = HebrewText.Display(liveEvent.message);
    }
}
