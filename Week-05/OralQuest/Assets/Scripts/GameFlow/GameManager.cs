using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int CompletedRepetitions { get; private set; }
    public int TotalRepetitions { get; private set; }
    public string SecretCode { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void CompleteLevel(int completed, int total, string code)
    {
        CompletedRepetitions = completed;
        TotalRepetitions = total;
        SecretCode = code;

        SceneManager.LoadScene("VictoryScene");
    }
}
