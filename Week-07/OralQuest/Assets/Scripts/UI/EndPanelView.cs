using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The closing card of a visit: a short summary, advice for the next visit,
/// a warm sentence about what the garden gave, and buttons to play again, go to the next visit
/// or go back to the menu.
/// </summary>
public class EndPanelView : MonoBehaviour
{
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private GameObject panel;
    [SerializeField] private HebrewLabel summary;
    [SerializeField] private HebrewLabel advice;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button againButton;
    [SerializeField, Tooltip("Starts the next level. Hidden on the last level.")]
    private Button nextButton;
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField, Tooltip("The sentence about what the garden gave to Nechama or Tzufit's chicks.")]
    private HebrewLabel gift;
    [SerializeField, Tooltip("The end card waits until the placement panel is closed.")]
    private PiecePlacementView placement;
    [SerializeField, Tooltip("Optional. Without it the built pieces are read from the saved garden memory.")]
    private GardenBuildKeeper buildKeeper;
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField, Min(0f), Tooltip("Time to enjoy the blooming garden before the card appears.")]
    private float showDelaySeconds = 3.5f;
    [SerializeField, Min(5)] private int visitsToRemember = 5;

    [Header("Texts (Hebrew)")]
    [SerializeField, Tooltip("{0} = repetitions done.")]
    private string summaryFormat = "הערוגה פורחת, ועשיתם {0} חזרות. תודה רבה.";
    [SerializeField] private string keepAdvice = "נתראה בביקור הבא, אולי עם כוס תה.";
    [SerializeField] private string easeAdvice = "אפשר לנסות רמה קלה יותר, אם נעים לכם. זה בסדר גמור.";
    [SerializeField] private string harderAdvice = "רוצים עוד זרעים? אפשר לנסות רמה אחרת, בלי לחץ.";
    [SerializeField, Tooltip("Used only when the story has nothing to say. One is shown after a visit, in turn by the number of the visit.")]
    private string[] giftSentences =
    {
        "הגינה שלכם נתנה היום עגבניות לנחמה. היא שמחה מאוד.",
        "אפרוחי צופית מצאו בגינה שלכם פינה חמימה לנוח בה.",
        "נחמה קטפה פרח מהגינה שלכם ושמה אותו על השולחן.",
        "צופית הביאה לאפרוחים גרגרים מהגינה שלכם.",
    };

    private void OnEnable()
    {
        puzzle.Solved += OnSolved;
        menuButton.onClick.AddListener(OpenMenu);
        againButton.onClick.AddListener(PlayAgain);
        if (nextButton != null) nextButton.onClick.AddListener(PlayNext);
        panel.SetActive(false);
    }

    private void OnDisable()
    {
        puzzle.Solved -= OnSolved;
        menuButton.onClick.RemoveListener(OpenMenu);
        againButton.onClick.RemoveListener(PlayAgain);
        if (nextButton != null) nextButton.onClick.RemoveListener(PlayNext);
    }

    private void OnSolved(SeedKind seed)
    {
        // The visit is recorded at once, like the remembered flowers. Only the card is delayed,
        // so leaving early does not lose the visit.
        var visit = new VisitRecord { helpPresses = puzzle.HelpPresses, wrongChoices = puzzle.WrongChoices };
        DifficultyAdvice result = DifficultyAdvisor.Advise(VisitHistoryStore.Add(visit, visitsToRemember));
        StartCoroutine(ShowAfterDelay(result));
    }

    private IEnumerator ShowAfterDelay(DifficultyAdvice result)
    {
        yield return new WaitForSeconds(showDelaySeconds);
        // The new garden piece comes first; the card appears once it was placed or put off.
        while (placement != null && placement.IsBusy) yield return null;

        summary.Set(string.Format(summaryFormat, spawner.ClearedDust));
        advice.Set(result == DifficultyAdvice.EaseDown ? easeAdvice
            : result == DifficultyAdvice.OfferHarder ? harderAdvice : keepAdvice);
        ShowGift();
        if (nextButton != null) nextButton.gameObject.SetActive(HasNextLevel());
        panel.SetActive(true);
    }

    private void ShowGift()
    {
        if (gift == null) return;
        string story = StoryLine();
        if (story != "")
        {
            gift.Set(story);
            return;
        }
        if (giftSentences == null || giftSentences.Length == 0)
        {
            gift.Set(string.Empty);
            return;
        }
        // The garden memory already counts this visit, so the first visit has the number 1.
        int visitNumber = Mathf.Max(1, GardenMemoryStore.Load().visits);
        gift.Set(giftSentences[(visitNumber - 1) % giftSentences.Length]);
    }

    // The chapter gift sentence mentions a piece the player built; without one the closing line of the chapter is used.
    private string StoryLine()
    {
        if (levelLoader == null) return "";
        var teller = new StoryTeller();
        GardenBuild build = buildKeeper != null ? buildKeeper.Build : GardenBuild.FromData(GardenMemoryStore.Load().build);
        StoryChapter chapter = teller.GetChapter(
            levelLoader.CurrentIndex, new DailyRhythm().GetTimeOfDay(DateTime.Now), teller.PlacedIds(build));
        return chapter.giftSentence != "" ? chapter.giftSentence : chapter.closingLine;
    }

    private bool HasNextLevel()
    {
        return levelLoader != null && levelLoader.Catalog != null
            && levelLoader.CurrentIndex + 1 < levelLoader.Catalog.levels.Count;
    }

    private void PlayNext()
    {
        if (!HasNextLevel()) return;
        LevelSelection.Create(levelLoader.CurrentIndex + 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OpenMenu() => SceneManager.LoadScene(menuSceneName);

    private void PlayAgain() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
