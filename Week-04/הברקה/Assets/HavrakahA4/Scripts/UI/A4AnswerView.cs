using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Lets the player type a guess and shows the result.</summary>
public sealed class A4AnswerView : MonoBehaviour
{
    [SerializeField] private A4PuzzleState puzzle;
    [SerializeField] private InputField input;
    [SerializeField] private Text typedText;
    [SerializeField] private Text attemptsText;
    [SerializeField] private Text feedbackText;
    [SerializeField] private Button checkButton;
    [Header("Texts")]
    [SerializeField] private string placeholder = "הקלידו כאן את הפתגם";
    [SerializeField] private string attemptsFormat = "ניסיונות שנותרו: {0}";
    [SerializeField] private string wrongMessage = "לא זה... הסתכלו שוב על הסביבה";

    private void OnEnable()
    {
        checkButton.onClick.AddListener(Check);
        input.onValueChanged.AddListener(ShowTyped);
        ShowTyped(input.text);
        ShowAttempts();
        input.ActivateInputField();
    }

    private void OnDisable()
    {
        checkButton.onClick.RemoveListener(Check);
        input.onValueChanged.RemoveListener(ShowTyped);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null &&
            (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
            Check();
    }

    public void Check()
    {
        if (puzzle == null || string.IsNullOrWhiteSpace(input.text)) return;
        if (!puzzle.Submit(input.text)) feedbackText.text = A4Rtl.Display(wrongMessage);
        ShowAttempts();
        if (isActiveAndEnabled) input.ActivateInputField();
    }

    // The InputField itself is invisible: it would draw Hebrew backwards.
    private void ShowTyped(string value)
    {
        bool empty = string.IsNullOrEmpty(value);
        typedText.text = A4Rtl.Display(empty ? placeholder : value);
        Color color = typedText.color;
        color.a = empty ? 0.45f : 1f;
        typedText.color = color;
    }

    private void ShowAttempts()
    {
        if (puzzle != null)
            attemptsText.text = A4Rtl.Display(string.Format(attemptsFormat, puzzle.AttemptsLeft));
    }
}
