using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class A4AntMover : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 4f;
    private CharacterController controller;
    private void Awake() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        if (Keyboard.current == null) return;
        Vector2 axes = Vector2.zero;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) axes.y++;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) axes.y--;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) axes.x++;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) axes.x--;
        Vector3 move = new Vector3(axes.x, 0f, axes.y).normalized;
        controller.SimpleMove(move * speed);
    }
}
