using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>The opening menu: one big button for every level in the catalog.</summary>
public class MainMenuView : MonoBehaviour
{
    [SerializeField] private LevelCatalog catalog;
    [SerializeField] private Button levelButtonTemplate;
    [SerializeField] private string gameSceneName = "DustLevel";

    private void Start()
    {
        for (int i = 0; i < catalog.levels.Count; i++)
        {
            int index = i;
            LevelDefinition level = catalog.levels[i];
            Button button = Instantiate(levelButtonTemplate, levelButtonTemplate.transform.parent);
            button.gameObject.SetActive(true);
            HebrewLabel[] labels = button.GetComponentsInChildren<HebrewLabel>();
            labels[0].Set(level.title);
            if (labels.Length > 1) labels[1].Set(level.description);
            button.onClick.AddListener(() => StartLevel(index));
        }
        levelButtonTemplate.gameObject.SetActive(false);
    }

    private void StartLevel(int index)
    {
        LevelSelection.Create(index);
        SceneManager.LoadScene(gameSceneName);
    }
}
