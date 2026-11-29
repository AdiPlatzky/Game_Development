using UnityEngine;
using TMPro;

public class VictoryScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text victoryText;

    void Start()
    {
        GameManager data = GameManager.Instance;

        if (data == null)
        {
            victoryText.text = "No game data found.";
            return;
        }

        victoryText.text =
            "Treasure found!\n\n" +
            "Exercises: " +
            data.CompletedRepetitions + " / " +
            data.TotalRepetitions + "\n" +
            "Secret code: " + data.SecretCode;
    }
}
