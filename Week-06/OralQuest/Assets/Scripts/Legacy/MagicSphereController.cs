using UnityEngine;

public class MagicSphereController : MonoBehaviour
{
    [SerializeField] private FaceTrackingReceiver receiver;
    [SerializeField] private float growthPerRep = 0.2f;
    [SerializeField] private float growthSpeed = 5f;
    [SerializeField] private float maxScaleMultiplier = 2f;

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (receiver == null)
            return;

        float growth = Mathf.Min(
            1f + receiver.Repetitions * growthPerRep,
            maxScaleMultiplier
        );

        Vector3 targetScale = initialScale * growth;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-growthSpeed * Time.deltaTime)
        );
    }
}
