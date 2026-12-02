using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The closing card of a visit: a short summary, advice for the next visit,
/// and buttons to play again or go back to the menu.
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
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField, Min(0f), Tooltip("Time to enjoy the blooming garden before the card appears.")]
    private float showDelaySeconds = 3.5f;
    [SerializeField, Min(5)] private int visitsToRemember = 5;

    [Header("Texts (Hebrew)")]
    [SerializeField, Tooltip("{0} = repetitions done.")]
    private string summaryFormat = "הערוגה פורחת. ביצעתם {0} חזרות.";
    [SerializeField] private string keepAdvice = "נתראה לפני הארוחה הבאה.";
    [SerializeField] private string easeAdvice = "אפשר לנסות רמה קלה יותר. אין שום בעיה בכך.";
    [SerializeField] private string harderAdvice = "רוצים עוד זרעים? אפשר לנסות רמה אחרת.";

    private void OnEnable()
    {
        puzzle.Solved += OnSolved;
        menuButton.onClick.AddListener(OpenMenu);
        againButton.onClick.AddListener(PlayAgain);
        panel.SetActive(false);
    }

    private void OnDisable()
    {
        puzzle.Solved -= OnSolved;
        menuButton.onClick.RemoveListener(OpenMenu);
        againButton.onClick.RemoveListener(PlayAgain);
    }

    private void OnSolved(SeedKind seed) => StartCoroutine(ShowAfterDelay());

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(showDelaySeconds);

        var visit = new VisitRecord { helpPresses = puzzle.HelpPresses, wrongChoices = puzzle.WrongChoices };
        DifficultyAdvice result = DifficultyAdvisor.Advise(VisitHistoryStore.Add(visit, visitsToRemember));

        summary.Set(string.Format(summaryFormat, spawner.ClearedDust));
        advice.Set(result == DifficultyAdvice.EaseDown ? easeAdvice
            : result == DifficultyAdvice.OfferHarder ? harderAdvice : keepAdvice);
        panel.SetActive(true);
    }

    private void OpenMenu() => SceneManager.LoadScene(menuSceneName);

    private void PlayAgain() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
