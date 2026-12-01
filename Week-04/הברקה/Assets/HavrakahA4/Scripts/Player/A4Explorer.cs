using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class A4Explorer : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float moveSpeed = 3.5f;
    [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
    [SerializeField] private Transform eyeCamera;
    [SerializeField] private float maxPitch = 75f;
    [SerializeField] private bool lockCursorOnStart = true;

    private CharacterController character;
    private float pitch;

    public void Configure(Transform cameraTransform) => eyeCamera = cameraTransform;

    private void Awake()
    {
        character = GetComponent<CharacterController>();
        if (eyeCamera == null)
        {
            Camera camera = GetComponentInChildren<Camera>();
            if (camera != null) eyeCamera = camera.transform;
        }
    }

    private void Start()
    {
        if (!lockCursorOnStart) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard == null || eyeCamera == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (mouse != null && mouse.rightButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 axes = Vector2.zero;
        if (keyboard.wKey.isPressed) axes.y++;
        if (keyboard.sKey.isPressed) axes.y--;
        if (keyboard.dKey.isPressed) axes.x++;
        if (keyboard.aKey.isPressed) axes.x--;
        axes = Vector2.ClampMagnitude(axes, 1f);
        Vector3 move = transform.right * axes.x + transform.forward * axes.y;
        character.SimpleMove(move * moveSpeed);

        if (mouse == null) return;
        Vector2 delta = mouse.delta.ReadValue();
        transform.Rotate(0f, delta.x * mouseSensitivity, 0f);
        pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, -maxPitch, maxPitch);
        eyeCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
