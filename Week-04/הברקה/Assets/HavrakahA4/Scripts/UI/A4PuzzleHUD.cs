using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class A4PuzzleHUD : MonoBehaviour
{
    [SerializeField] private A4PuzzleState puzzle;
    [SerializeField] private A4BellCollision bell;
    private int count;
    private string lastClue = "Explore the scene; look at colored objects and press E.";
    private string guess = "";
    private string feedback = "";
    private string bellStatus = "F: launch alarm ball";
    private bool answerOpen;
    private bool won;
    private bool lost;

    public void Configure(A4PuzzleState owner, A4BellCollision bellDetector)
    {
        puzzle = owner;
        bell = bellDetector;
    }

    private void OnEnable()
    {
        if (puzzle != null)
        {
            puzzle.ClueFound += OnClue;
            puzzle.PuzzleSolved += OnWin;
            puzzle.PuzzleFailed += OnLose;
        }
        if (bell != null) bell.BellRang += OnBell;
    }
    private void OnDisable()
    {
        if (puzzle != null)
        {
            puzzle.ClueFound -= OnClue;
            puzzle.PuzzleSolved -= OnWin;
            puzzle.PuzzleFailed -= OnLose;
        }
        if (bell != null) bell.BellRang -= OnBell;
    }
    private void OnClue(string description, int total) { count = total; lastClue = description; }
    private void OnBell(float speed, int contacts) { bellStatus = "BELL HIT! Collision detected"; }
    private void OnWin() { won = true; ShowEndScreen(); }
    private void OnLose() { lost = true; ShowEndScreen(); }
    private void ShowEndScreen()
    {
        answerOpen = false;
        SetCursorLocked(false);
    }
    private void Update()
    {
        if (won || lost || Keyboard.current == null) return;
        if (Keyboard.current.tabKey.wasPressedThisFrame) TogglePanel();
    }
    private void LateUpdate()
    {
        // The cursor may be recaptured elsewhere (right-click), so keep the UI in step.
        if (Cursor.lockState != CursorLockMode.Locked) return;
        if (won || lost) SetCursorLocked(false);
        else answerOpen = false;
    }
    private void TogglePanel()
    {
        answerOpen = !answerOpen;
        SetCursorLocked(!answerOpen);
    }
    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
    private void OnGUI()
    {
        if (won) { DrawEndScreen("WIN SCREEN - AHA!", "You solved the hidden proverb."); return; }
        if (lost) { DrawEndScreen("GAME OVER", "No attempts left. The thief got away."); return; }

        GUI.Box(new Rect(10, 10, 405, 112), "HAVRAKAH - Puzzle 1");
        GUI.Label(new Rect(24, 35, 380, 24), "WASD + Mouse: walk | E: examine | F: bell");
        GUI.Label(new Rect(24, 59, 380, 24), "Clues found: " + count + " | " + bellStatus);
        GUI.Label(new Rect(24, 83, 380, 32), lastClue);

        if (GUI.Button(new Rect(Screen.width - 174, 12, 162, 34),
                       answerOpen ? "Close answer" : "Solve [Tab]")) TogglePanel();

        if (answerOpen) DrawAnswerPanel();
        else if (Cursor.lockState == CursorLockMode.Locked)
            GUI.Label(new Rect(Screen.width / 2f - 7f, Screen.height / 2f - 14f, 30f, 28f), "+");
        // Browsers capture the mouse only after a click.
        else if (GUI.Button(new Rect(Screen.width / 2f - 110f, Screen.height / 2f - 25f, 220f, 50f),
                            "Click to play"))
            SetCursorLocked(true);
    }

    private void DrawAnswerPanel()
    {
        float width = Mathf.Min(440f, Screen.width - 30f);
        float left = (Screen.width - width) / 2f;
        float top = (Screen.height - 190f) / 2f;
        GUI.Box(new Rect(left, top, width, 190), "Guess the proverb");
        int attemptsLeft = puzzle != null ? puzzle.AttemptsLeft : 0;
        GUI.Label(new Rect(left + 15, top + 35, width - 30, 24),
            "Type your answer (Hebrew). Attempts left: " + attemptsLeft);
        guess = GUI.TextField(new Rect(left + 15, top + 63, width - 30, 32), guess, 100);
        if (GUI.Button(new Rect(left + 15, top + 110, 130, 30), "Check answer"))
            feedback = puzzle != null && puzzle.Submit(guess) ? "Correct!" : "Try again.";
        GUI.Label(new Rect(left + 155, top + 114, width - 170, 28), feedback);
        GUI.Label(new Rect(left + 15, top + 150, width - 30, 25), "Tab or right-click closes the panel.");
    }

    private void DrawEndScreen(string title, string message)
    {
        float x = Screen.width / 2f - 190f;
        float y = Screen.height / 2f - 62f;
        GUI.Box(new Rect(x, y, 380, 124), title);
        GUI.Label(new Rect(x + 30, y + 43, 340, 25), message);
        if (GUI.Button(new Rect(x + 50, y + 82, 280, 30), "Play Again"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
