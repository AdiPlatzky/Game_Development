using UnityEngine;

/// <summary>
/// Nechama, the neighbor, speaks in a bubble at the top of the screen.
/// All her lines are editable in the Inspector.
/// </summary>
public class NarratorView : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private GardenKeeper keeper;
    [SerializeField] private HebrewLabel bubbleText;

    [Header("Lines (Hebrew)")]
    [SerializeField] private string guidedWelcome = "שלום, אני נחמה, השכנה. הגינה הזאת לא ממהרת.";
    [SerializeField] private string plainWelcome = "ברוכים השבים לגינה. בקצב שלכם.";
    [SerializeField, Tooltip("{0} is the number of this visit. Added to the welcome from the second visit.")]
    private string visitNumberLine = "זה הביקור מספר {0}.";
    [SerializeField] private string[] afterEachLeaf =
    {
        "יפה. נבט קטן יצא מהאדמה.", "עוד אחד, בלי למהר.", "הגינה מתעוררת.", "כמעט שם.", "עוד קצת.",
    };
    [SerializeField, Tooltip("{0} is replaced by the color name.")]
    private string note = "אולי משהו {0} לפינה?";
    [SerializeField] private string wrongChoice = "אולי בפינה אחרת? נסו זרע אחר.";
    [SerializeField, Tooltip("{0} is replaced by the color name.")]
    private string hint = "רמז: הצבע הוא {0}.";
    [SerializeField] private string solved = "איזה יופי. הגינה פורחת.";

    private void OnEnable()
    {
        levelLoader.LevelStarted += OnLevelStarted;
        spawner.LeafCleared += OnLeafCleared;
        puzzle.PuzzleAvailable += OnPuzzleAvailable;
        puzzle.WrongAnswer += OnWrongAnswer;
        puzzle.HintChanged += OnHintChanged;
        puzzle.Solved += OnSolved;
    }

    private void OnDisable()
    {
        levelLoader.LevelStarted -= OnLevelStarted;
        spawner.LeafCleared -= OnLeafCleared;
        puzzle.PuzzleAvailable -= OnPuzzleAvailable;
        puzzle.WrongAnswer -= OnWrongAnswer;
        puzzle.HintChanged -= OnHintChanged;
        puzzle.Solved -= OnSolved;
    }

    private void OnLevelStarted(LevelDefinition level)
    {
        if (level.guided) { bubbleText.Set(guidedWelcome); return; }
        bool returning = keeper != null && keeper.VisitNumber > 1;
        bubbleText.Set(returning ? plainWelcome + " " + string.Format(visitNumberLine, keeper.VisitNumber) : plainWelcome);
    }

    private void OnLeafCleared(int index, Vector3 position)
    {
        if (spawner.IsComplete || afterEachLeaf.Length == 0) return;
        bubbleText.Set(afterEachLeaf[index % afterEachLeaf.Length]);
    }

    private void OnPuzzleAvailable() =>
        bubbleText.Set(string.Format(note, puzzle.Choices.Correct.hebrewName));

    private void OnWrongAnswer(SeedKind chosen) => bubbleText.Set(wrongChoice);

    private void OnHintChanged() =>
        bubbleText.Set(string.Format(hint, puzzle.Choices.Correct.hebrewName));

    private void OnSolved(SeedKind seed) => bubbleText.Set(solved);
}
