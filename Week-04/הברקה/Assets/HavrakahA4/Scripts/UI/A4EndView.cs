using UnityEngine;
using UnityEngine.UI;

/// <summary>Writes the win or lose message on the end screen.</summary>
public sealed class A4EndView : MonoBehaviour
{
    [SerializeField] private A4PuzzleState puzzle;
    [SerializeField] private Text titleText;
    [SerializeField] private Text bodyText;
    [SerializeField, Min(10)] private int lineLength = 46;
    [Header("Win")]
    [SerializeField] private string winTitle = "אהה! פענחתם את התעלומה";
    [SerializeField, TextArea] private string winBody =
        "\"על ראש הגנב בוער הכובע\"\nמי שאשם מסגיר את עצמו: הפעמון צלצל, והסוחר מיהר לתפוס את כובעו המעשן. התכשיט הוחזר לדוכן.";
    [Header("Lose")]
    [SerializeField] private string loseTitle = "הגנב נמלט";
    [SerializeField, TextArea] private string loseBody =
        "נגמרו הניסיונות. התעלומה עדיין מחכה לכם בשוק.";

    private void OnEnable()
    {
        if (puzzle == null) return;
        puzzle.PuzzleSolved += ShowWin;
        puzzle.PuzzleFailed += ShowLose;
    }

    private void OnDisable()
    {
        if (puzzle == null) return;
        puzzle.PuzzleSolved -= ShowWin;
        puzzle.PuzzleFailed -= ShowLose;
    }

    private void ShowWin() => Show(winTitle, winBody);
    private void ShowLose() => Show(loseTitle, loseBody);

    private void Show(string title, string body)
    {
        titleText.text = A4Rtl.Display(title);
        bodyText.text = A4Rtl.Display(body, lineLength);
    }
}
