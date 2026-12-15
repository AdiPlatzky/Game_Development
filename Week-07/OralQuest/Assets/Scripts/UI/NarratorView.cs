using System;
using UnityEngine;

/// <summary>
/// Nechama, the neighbor, speaks in a bubble at the top of the screen.
/// At the start of a level she opens the chapter of the story: an everyday moment (tea, lunch,
/// the quiet evening) and something the player built. The other lines are editable in the Inspector.
/// </summary>
public class NarratorView : MonoBehaviour
{
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private SeedPuzzle puzzle;
    [Tooltip("Kept for the scene wiring. The chapter opening no longer needs it.")]
    [SerializeField] private GardenKeeper keeper;
    [SerializeField] private HebrewLabel bubbleText;
    [Tooltip("Optional. Without it the built pieces are read from the saved garden memory.")]
    [SerializeField] private GardenBuildKeeper buildKeeper;
    [Tooltip("Optional. Without it Nechama says nothing about the extra chores.")]
    [SerializeField] private ChoreSession choreSession;

    [Header("Chore lines (Hebrew)")]
    [SerializeField, Tooltip("{0} is the title of the chore.")]
    private string choreStart = "בואו נעשה יחד משהו קטן בגינה: {0}.";
    [SerializeField, Tooltip("One line after each chore, in turn.")]
    private string[] afterEachChore = { "יפה מאוד, כך בדיוק.", "עוד אחד מוכן. אין שום מהירות.", "איזה יופי, תודה לכם." };
    [SerializeField] private string afterAllChores = "ועכשיו נעזור לרוח לטאטא את העלים, בנחת.";

    [Header("Lines (Hebrew)")]
    [SerializeField] private string[] afterEachLeaf =
    {
        "יפה. נבט קטן יצא מהאדמה.", "עוד אחד, בלי למהר.", "הגינה מתעוררת.", "כמעט שם.", "עוד קצת.",
    };
    [SerializeField, Tooltip("{0} is replaced by the color name.")]
    private string note = "אולי משהו {0} לפינה?";
    [SerializeField, Tooltip("Shown instead of the note when the level does not give the color away yet.")]
    private string neutralNote = "הגינה מחכה לזרע. איזה זרע יתאים לפינה?";
    [SerializeField] private string wrongChoice = "אולי בפינה אחרת? נסו זרע אחר, יש זמן.";
    [SerializeField, Tooltip("{0} is replaced by the color name.")]
    private string hint = "רמז קטן: הצבע הוא {0}.";
    [SerializeField] private string solved = "איזה יופי. הגינה פורחת.";

    private readonly StoryTeller storyTeller = new StoryTeller();
    private readonly DailyRhythm rhythm = new DailyRhythm();
    private int choresDone;

    private void OnEnable()
    {
        levelLoader.LevelStarted += OnLevelStarted;
        spawner.LeafCleared += OnLeafCleared;
        puzzle.PuzzleAvailable += OnPuzzleAvailable;
        puzzle.WrongAnswer += OnWrongAnswer;
        puzzle.HintChanged += OnHintChanged;
        puzzle.Solved += OnSolved;
        if (choreSession != null)
        {
            choreSession.StageStarted += OnChoreStarted;
            choreSession.StageCompleted += OnChoreCompleted;
            choreSession.AllExtraStagesCompleted += OnAllChoresCompleted;
        }
    }

    private void OnDisable()
    {
        if (choreSession != null)
        {
            choreSession.StageStarted -= OnChoreStarted;
            choreSession.StageCompleted -= OnChoreCompleted;
            choreSession.AllExtraStagesCompleted -= OnAllChoresCompleted;
        }
        levelLoader.LevelStarted -= OnLevelStarted;
        spawner.LeafCleared -= OnLeafCleared;
        puzzle.PuzzleAvailable -= OnPuzzleAvailable;
        puzzle.WrongAnswer -= OnWrongAnswer;
        puzzle.HintChanged -= OnHintChanged;
        puzzle.Solved -= OnSolved;
    }

    private void OnLevelStarted(LevelDefinition level)
    {
        // The text is built in code, so an old text saved in the scene cannot hide the story.
        if (level.guided) { bubbleText.Set(StoryTeller.GuidedWelcomeLine); return; }
        StoryChapter chapter = storyTeller.GetChapter(
            levelLoader.CurrentIndex, rhythm.GetTimeOfDay(DateTime.Now), storyTeller.PlacedIds(CurrentBuild()));
        bubbleText.Set(chapter.OpeningText);
    }

    private GardenBuild CurrentBuild() =>
        buildKeeper != null ? buildKeeper.Build : GardenBuild.FromData(GardenMemoryStore.Load().build);

    private void OnChoreStarted(ChoreDefinition chore) =>
        bubbleText.Set(string.Format(choreStart, chore.title));

    private void OnChoreCompleted(ChoreDefinition chore)
    {
        if (afterEachChore.Length == 0) return;
        bubbleText.Set(afterEachChore[choresDone % afterEachChore.Length]);
        choresDone++;
    }

    private void OnAllChoresCompleted() => bubbleText.Set(afterAllChores);

    private void OnLeafCleared(int index, Vector3 position)
    {
        if (spawner.IsComplete || afterEachLeaf.Length == 0) return;
        bubbleText.Set(afterEachLeaf[index % afterEachLeaf.Length]);
    }

    // The color is named only when the level shows the hint (Immediate mode, or after the hint
    // was asked for or triggered by a mistake). Otherwise the note stays neutral, so the hint
    // modes really change what the player has to work out.
    private void OnPuzzleAvailable() =>
        bubbleText.Set(puzzle.HintVisible
            ? string.Format(note, puzzle.Choices.Correct.hebrewName)
            : neutralNote);

    private void OnWrongAnswer(SeedKind chosen) => bubbleText.Set(wrongChoice);

    private void OnHintChanged() =>
        bubbleText.Set(string.Format(hint, puzzle.Choices.Correct.hebrewName));

    private void OnSolved(SeedKind seed) => bubbleText.Set(solved);
}
