using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class A4AntHUD : MonoBehaviour
{
    [SerializeField] private A4AntGame game;
    private int collected;
    private int total = 3;
    private bool finished;

    public void Configure(A4AntGame antGame) => game = antGame;
    private void OnEnable()
    {
        if (game == null) return;
        game.LeafCollected += OnLeaf;
        game.Finished += OnFinished;
    }
    private void OnDisable()
    {
        if (game == null) return;
        game.LeafCollected -= OnLeaf;
        game.Finished -= OnFinished;
    }
    private void OnLeaf(int n, int max) { collected = n; total = max; }
    private void OnFinished() => finished = true;

    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 360, 100), "AT GRASS LEVEL - Prototype 2");
        GUI.Label(new Rect(25, 40, 330, 25), "Move the ant with WASD / arrow keys");
        GUI.Label(new Rect(25, 65, 330, 25), $"Leaves collected: {collected}/{total}");
        if (finished)
        {
            GUI.Box(new Rect(Screen.width / 2f - 170, Screen.height / 2f - 40, 340, 80),
                "WIN! You found all three leaves.");
        }
        if (GUI.Button(new Rect(Screen.width - 175, 10, 165, 34), "Havrakah puzzle"))
            SceneManager.LoadScene("A4_Havrakah");
    }
}
