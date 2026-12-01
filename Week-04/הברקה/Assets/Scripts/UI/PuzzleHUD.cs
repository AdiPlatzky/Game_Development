
using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleHUD : MonoBehaviour
{
    [SerializeField] private PuzzleProgress progress;
    [SerializeField] private PuzzleAnswer answer;

    private int clueCount;
    private string lastClue = "Explore the market!";
    private string guess = "";
    private string feedback = "";

    private bool solved;
    private bool answerPanelOpen;

    private void OnEnable()
    {
        if (progress != null)
            progress.OnClueFound += HandleClueFound;

        if (answer != null)
            answer.OnSolved += HandleSolved;
    }

    private void OnDisable()
    {
        if (progress != null)
            progress.OnClueFound -= HandleClueFound;

        if (answer != null)
            answer.OnSolved -= HandleSolved;
    }

    private void HandleClueFound(string description, int count)
    {
        clueCount = count;
        lastClue = description;
    }

    private void HandleSolved()
    {
        solved = true;
        answerPanelOpen = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (solved || Keyboard.current == null)
            return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
            ToggleAnswerPanel();
    }

    private void ToggleAnswerPanel()
    {
        answerPanelOpen = !answerPanelOpen;

        Cursor.lockState = answerPanelOpen
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = answerPanelOpen;
    }

    private void OnGUI()
    {
        if (solved)
        {
            GUI.Box(
                new Rect(
                    Screen.width / 2f - 200,
                    Screen.height / 2f - 60,
                    400, 120
                ),
                "SUCCESS! You solved the puzzle!"
            );
            return;
        }

        // Small clue display
        GUI.Box(
            new Rect(15, 15, 380, 105),
            "HAVRAKAH"
        );

        GUI.Label(
            new Rect(30, 45, 350, 25),
            "Clues found: " + clueCount
        );

        GUI.Label(
            new Rect(30, 70, 350, 45),
            lastClue
        );

        // Answer button in the top-right corner
        if (GUI.Button(
            new Rect(Screen.width - 175, 15, 160, 40),
            answerPanelOpen ? "Close answer" : "Solve puzzle"
        ))
        {
            ToggleAnswerPanel();
        }

        if (!answerPanelOpen)
            return;

        float panelWidth = Mathf.Min(440f, Screen.width - 30f);
        float left = (Screen.width - panelWidth) / 2f;
        float top = (Screen.height - 200f) / 2f;

        GUI.Box(
            new Rect(left, top, panelWidth, 200),
            "Your answer"
        );

        GUI.Label(
            new Rect(left + 20, top + 40, panelWidth - 40, 25),
            "Type the proverb:"
        );

        guess = GUI.TextField(
            new Rect(left + 20, top + 70, panelWidth - 40, 30),
            guess, 100
        );

        if (GUI.Button(
            new Rect(left + 20, top + 115, 150, 32),
            "Check Answer"
        ))
        {
            if (answer == null)
            {
                Debug.LogError("PuzzleAnswer is missing!");
                return;
            }

            feedback = answer.SubmitAnswer(guess)
                ? "Correct!"
                : "Not quite. Keep exploring!";
        }

        GUI.Label(
            new Rect(left + 20, top + 160, panelWidth - 40, 25),
            feedback
        );
    }
}
