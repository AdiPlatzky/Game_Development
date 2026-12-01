
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonExplorer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private Transform playerCamera;

    private CharacterController controller;
    private float verticalLook;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>().transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // WASD movement
        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;

        Vector3 direction =
            transform.right * input.x +
            transform.forward * input.y;

        controller.SimpleMove(
            Vector3.ClampMagnitude(direction, 1f) * moveSpeed
        );

        // Press Escape to release the mouse
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Click the Game view to capture the mouse again
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Look around with the mouse
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        transform.Rotate(
            Vector3.up * mouseDelta.x * mouseSensitivity
        );

        verticalLook -= mouseDelta.y * mouseSensitivity;
        verticalLook = Mathf.Clamp(verticalLook, -75f, 75f);

        playerCamera.localRotation =
            Quaternion.Euler(verticalLook, 0f, 0f);
    }
}
