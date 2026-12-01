using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleView : MonoBehaviour
{
    [SerializeField] private PuzzleManager puzzle;
    [SerializeField] private GameObject drawerPanel;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Button drawer1;
    [SerializeField] private Button drawer2;
    [SerializeField] private Button drawer3;

    private TMP_Text label1, label2, label3;
    private bool subscribed;

    private void OnEnable()
    {
        if (puzzle == null || drawerPanel == null || feedbackText == null ||
            drawer1 == null || drawer2 == null || drawer3 == null)
        {
            Debug.LogError("Assign all PuzzleView fields.", this);
            return;
        }
        label1 = drawer1.GetComponentInChildren<TMP_Text>(true);
        label2 = drawer2.GetComponentInChildren<TMP_Text>(true);
        label3 = drawer3.GetComponentInChildren<TMP_Text>(true);
        if (label1 == null || label2 == null || label3 == null)
        {
            Debug.LogError("Drawer buttons must contain TMP labels.", this);
            return;
        }

        label2.text = puzzle.SecretCode;
        puzzle.PuzzleAvailable += ShowPuzzle;
        puzzle.WrongAnswer += ShowWrongAnswer;
        drawer1.onClick.AddListener(ChooseFirst);
        drawer2.onClick.AddListener(ChooseSecond);
        drawer3.onClick.AddListener(ChooseThird);
        subscribed = true;
        drawerPanel.SetActive(puzzle.IsAvailable);
    }

    private void OnDisable()
    {
        if (!subscribed) return;
        puzzle.PuzzleAvailable -= ShowPuzzle;
        puzzle.WrongAnswer -= ShowWrongAnswer;
        drawer1.onClick.RemoveListener(ChooseFirst);
        drawer2.onClick.RemoveListener(ChooseSecond);
        drawer3.onClick.RemoveListener(ChooseThird);
        subscribed = false;
    }

    private void ShowPuzzle()
    {
        feedbackText.text = "Choose the correct drawer";
        drawerPanel.SetActive(true);
    }

    private void ShowWrongAnswer()
    {
        feedbackText.text = "Look at the map again!";
    }

    private void ChooseFirst() => puzzle.ChooseDrawer(label1.text);
    private void ChooseSecond() => puzzle.ChooseDrawer(label2.text);
    private void ChooseThird() => puzzle.ChooseDrawer(label3.text);
}
