using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The first thing a new player sees: Tzufit says what the game is for and how to play it, in three
/// short steps. It shows once per browser (or device) and goes away when the player touches the button.
/// Nothing in the game waits for it, and it never appears again by itself.
/// </summary>
public class YardWelcomeView : MonoBehaviour
{
    private const string SeenKey = "oralquest.yard.welcome";

    [SerializeField] private GameObject panel;
    [SerializeField] private Button startButton;
    [SerializeField] private RectTransform bird;
    [SerializeField] private float bobHeight = 10f;
    [SerializeField] private float bobSpeed = 3f;

    private Vector2 birdRest;

    private void Awake()
    {
        birdRest = bird.anchoredPosition;
        startButton.onClick.AddListener(Close);
        panel.SetActive(PlayerPrefs.GetInt(SeenKey, 0) == 0);
    }

    private void Update()
    {
        if (!panel.activeSelf) return;
        bird.anchoredPosition = birdRest + Vector2.up * (Mathf.Sin(Time.unscaledTime * bobSpeed) * bobHeight);
    }

    private void Close()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        panel.SetActive(false);
    }
}
