using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Shows Nechama's story: the list of chapters, then one short page at a time. Nothing moves by itself.
/// The last page of a chapter offers to play its level.
/// </summary>
public class YardStoryView : MonoBehaviour
{
    private const string PlantKey = "oralquest.story.plant";

    [SerializeField] private GameObject panel;
    [SerializeField] private HebrewLabel title;
    [SerializeField] private HebrewLabel words;
    [SerializeField, Tooltip("One for every chapter.")] private Button[] chapterButtons = new Button[0];
    [SerializeField, Tooltip("Same order as GardenStory.Plants.")] private Button[] plantButtons = new Button[0];
    [SerializeField] private Button nextButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button backButton;
    [SerializeField] private string listTitle = "הסיפורים של נחמה";
    [SerializeField] private string gameSceneName = "DustLevel";

    private int chapter, page;

    public bool IsOpen => panel.activeSelf;

    private void Awake()
    {
        for (int i = 0; i < chapterButtons.Length; i++)
        {
            int index = i;
            chapterButtons[i].onClick.AddListener(() => ShowPage(index, 0));
        }
        for (int i = 0; i < plantButtons.Length; i++)
        {
            int plant = i;
            plantButtons[i].onClick.AddListener(() =>
            {
                PlayerPrefs.SetInt(PlantKey, plant);
                ShowPage(chapter, page + 1);
            });
        }
        nextButton.onClick.AddListener(() => ShowPage(chapter, page + 1));
        playButton.onClick.AddListener(Play);
        backButton.onClick.AddListener(Close);
        panel.SetActive(false);
    }

    /// <summary>Opens the list of chapters.</summary>
    public void Open()
    {
        panel.SetActive(true);
        title.Set(listTitle);
        words.Set("");
        Show(chapterButtons, true);
        Show(plantButtons, false);
        nextButton.gameObject.SetActive(false);
        playButton.gameObject.SetActive(false);
    }

    public void Close() => panel.SetActive(false);

    private void ShowPage(int newChapter, int newPage)
    {
        chapter = newChapter;
        page = newPage;
        title.Set(GardenStory.TitleOf(chapter));
        words.Set(GardenStory.Page(chapter, page, PlayerPrefs.GetInt(PlantKey, 0)));
        bool asks = GardenStory.AsksForPlant(chapter, page);
        bool last = page >= GardenStory.PageCount(chapter) - 1;
        Show(chapterButtons, false);
        Show(plantButtons, asks);
        nextButton.gameObject.SetActive(!asks && !last);
        playButton.gameObject.SetActive(!asks && last);
    }

    private void Play()
    {
        LevelSelection.Create(chapter);
        SceneManager.LoadScene(gameSceneName);
    }

    private static void Show(Button[] buttons, bool shown)
    {
        foreach (Button button in buttons) button.gameObject.SetActive(shown);
    }
}
