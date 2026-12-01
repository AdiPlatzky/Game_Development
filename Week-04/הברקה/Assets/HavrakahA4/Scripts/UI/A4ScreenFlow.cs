using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Decides which screen is visible and whether the mouse is captured.</summary>
public sealed class A4ScreenFlow : MonoBehaviour
{
    [SerializeField] private A4PuzzleState puzzle;
    [Header("Screens")]
    [SerializeField] private GameObject introScreen;
    [SerializeField] private GameObject hudScreen;
    [SerializeField] private GameObject answerScreen;
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject endScreen;
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button solveButton;
    [SerializeField] private Button closeAnswerButton;
    [SerializeField] private Button replayButton;

    private bool started;
    private bool answerOpen;

    private bool IsOver => puzzle != null && puzzle.IsOver;

    private void OnEnable()
    {
        startButton.onClick.AddListener(StartGame);
        resumeButton.onClick.AddListener(Resume);
        solveButton.onClick.AddListener(ToggleAnswer);
        closeAnswerButton.onClick.AddListener(ToggleAnswer);
        replayButton.onClick.AddListener(Replay);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(StartGame);
        resumeButton.onClick.RemoveListener(Resume);
        solveButton.onClick.RemoveListener(ToggleAnswer);
        closeAnswerButton.onClick.RemoveListener(ToggleAnswer);
        replayButton.onClick.RemoveListener(Replay);
    }

    private void Start()
    {
        SetCursorLocked(false);
        Refresh();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame) ToggleAnswer();
    }

    private void LateUpdate()
    {
        // The mouse may be recaptured elsewhere (right-click), so keep the screens in step.
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            if (!started || IsOver) SetCursorLocked(false);
            else answerOpen = false;
        }
        if (IsOver && Cursor.lockState != CursorLockMode.None) SetCursorLocked(false);
        Refresh();
    }

    public void StartGame()
    {
        started = true;
        SetCursorLocked(true);
        Refresh();
    }

    public void ToggleAnswer()
    {
        if (!started || IsOver) return;
        answerOpen = !answerOpen;
        SetCursorLocked(!answerOpen);
        Refresh();
    }

    private void Resume() => SetCursorLocked(true);

    private void Replay() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    private void Refresh()
    {
        bool playing = started && !IsOver;
        introScreen.SetActive(!started);
        hudScreen.SetActive(playing);
        answerScreen.SetActive(playing && answerOpen);
        pauseScreen.SetActive(playing && !answerOpen && Cursor.lockState != CursorLockMode.Locked);
        endScreen.SetActive(IsOver);
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
