using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class WindCaster : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float launchOffset = 0.6f;
    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public Vector3 AlignAndGetLaunchPosition(Vector3 desiredLaunchPosition)
    {
        // A valid gesture advances the avatar to the next dust lane.
        Vector3 desiredPosition = desiredLaunchPosition - Vector3.up * launchOffset;
        controller.Move(desiredPosition - transform.position);
        return transform.position + Vector3.up * launchOffset;
    }
}
