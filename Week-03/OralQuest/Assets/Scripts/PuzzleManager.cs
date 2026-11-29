using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private DustSpawner dustSpawner;
    [SerializeField] private GameObject drawerPanel;
    [SerializeField] private TMP_Text feedbackText;

    [SerializeField] private Button drawer1;
    [SerializeField] private Button drawer2;
    [SerializeField] private Button drawer3;

    private bool puzzleRevealed = false;
    private bool puzzleSolved = false;

    void Start()
    {
        drawerPanel.SetActive(false);

        // Set the correct answer directly from the secret code
        drawer2.GetComponentInChildren<TMP_Text>(true).text =
            dustSpawner.SecretCode;

        // Connect buttons to their actions
        drawer1.onClick.AddListener(() => ChooseDrawer(drawer1));
        drawer2.onClick.AddListener(() => ChooseDrawer(drawer2));
        drawer3.onClick.AddListener(() => ChooseDrawer(drawer3));
    }

    void Update()
    {
        if (!puzzleRevealed && dustSpawner.IsComplete)
        {
            puzzleRevealed = true;
            drawerPanel.SetActive(true);
        }
    }

    private void ChooseDrawer(Button drawer)
    {
        if (!puzzleRevealed || puzzleSolved)
            return;

        string selectedCode =
            drawer.GetComponentInChildren<TMP_Text>().text.Trim();

        string secretCode = dustSpawner.SecretCode.Trim();

        Debug.Log($"Selected: {selectedCode}, Expected: {secretCode}");

        if (selectedCode == secretCode)
        {
            puzzleSolved = true;

            GameManager.Instance.CompleteLevel(
                dustSpawner.ClearedDust,
                dustSpawner.TotalDust,
                secretCode
            );
        }
        else
        {
            feedbackText.text = "Look at the map again!";
        }
    }
}
