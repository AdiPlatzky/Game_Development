using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>The therapist's button that opens one more visit now, with the settings just chosen.</summary>
[RequireComponent(typeof(Button))]
public class YardReopenButton : MonoBehaviour
{
    private void Awake() => GetComponent<Button>().onClick.AddListener(Reopen);

    private static void Reopen()
    {
        YardSave yard = YardStore.Load();
        yard.visitSlot = "";
        YardStore.Save(yard);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
