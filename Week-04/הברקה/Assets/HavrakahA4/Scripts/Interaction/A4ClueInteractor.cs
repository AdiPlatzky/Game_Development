using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class A4ClueInteractor : MonoBehaviour
{
    [SerializeField, Min(0.5f)] private float reach = 5f;
    [SerializeField, Range(0.05f, 1.2f)] private float aimTolerance = 0.65f;

    /// <summary>Raised when the clue the player can examine changes (null means none).</summary>
    public event Action<A4Clue> FocusChanged;
    public A4Clue Focus { get; private set; }

    private void Update()
    {
        // A free cursor means the player is typing or in a menu.
        bool playing = Cursor.lockState == CursorLockMode.Locked;
        SetFocus(playing ? FindClue() : null);
        if (Focus != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            Focus.Inspect();
    }

    private void OnDisable() => SetFocus(null);

    private void SetFocus(A4Clue clue)
    {
        if (clue == Focus) return;
        Focus = clue;
        FocusChanged?.Invoke(clue);
    }

    public A4Clue FindClue()
    {
        // SphereCast is a forgiving ray-shaped physics query; it does not use OnTriggerEnter.
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hits = Physics.SphereCastAll(ray, aimTolerance, reach,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        A4Clue nearest = null;
        float closest = float.PositiveInfinity;
        foreach (RaycastHit hit in hits)
        {
            A4Clue clue = hit.collider.GetComponentInParent<A4Clue>();
            if (clue == null || hit.distance >= closest) continue;
            nearest = clue;
            closest = hit.distance;
        }
        return nearest;
    }
}
