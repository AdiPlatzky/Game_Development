using UnityEngine;
using TMPro;

public class ProgressTextController : MonoBehaviour
{
    [SerializeField] private FaceTrackingReceiver receiver;
    [SerializeField] private int targetRepetitions = 5;

    private TMP_Text progressText;

    void Awake()
    {
        progressText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (receiver == null || progressText == null)
            return;

        int currentRepetitions = Mathf.Clamp(
            receiver.Repetitions,
            0,
            targetRepetitions
        );

        progressText.text =
            $"{currentRepetitions} / {targetRepetitions}";
    }
}
