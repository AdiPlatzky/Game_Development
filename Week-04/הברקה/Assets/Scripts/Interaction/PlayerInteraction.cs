
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField]
    private float interactionDistance = 6f;

    void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        Debug.Log("E PRESSED");

        Ray ray = new Ray(transform.position, transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            Debug.Log("NO OBJECT IN RANGE");
            return;
        }

        Debug.Log("HIT OBJECT: " + hit.collider.gameObject.name);

        PuzzleClue clue =
            hit.collider.GetComponentInParent<PuzzleClue>();

        if (clue == null)
        {
            Debug.Log("OBJECT HAS NO PUZZLE CLUE");
            return;
        }

        clue.Inspect();
    }
}
