using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Loads a scene when its button is pressed. Used for the always-available "תפריט" button.</summary>
[RequireComponent(typeof(Button))]
public class SceneLoadButton : MonoBehaviour
{
    [SerializeField] private string sceneName = "MainMenu";

    private Button button;

    private void OnEnable()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Load);
    }

    private void OnDisable() => button.onClick.RemoveListener(Load);

    private void Load() => SceneManager.LoadScene(sceneName);
}
