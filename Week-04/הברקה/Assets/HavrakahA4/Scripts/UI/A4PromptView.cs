using UnityEngine;
using UnityEngine.UI;

/// <summary>Tells the player what can be examined right now.</summary>
public sealed class A4PromptView : MonoBehaviour
{
    [SerializeField] private A4ClueInteractor interactor;
    [SerializeField] private GameObject prompt;
    [SerializeField] private Text promptText;
    [Header("Texts")]
    [SerializeField] private string promptFormat = "לחצו E כדי לבדוק: {0}";

    private void OnEnable()
    {
        if (interactor == null) return;
        interactor.FocusChanged += Show;
        Show(interactor.Focus);
    }

    private void OnDisable()
    {
        if (interactor != null) interactor.FocusChanged -= Show;
    }

    private void Show(A4Clue clue)
    {
        prompt.SetActive(clue != null);
        if (clue != null) promptText.text = A4Rtl.Display(string.Format(promptFormat, clue.Title));
    }
}
