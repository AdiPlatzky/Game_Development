using UnityEngine;
using UnityEngine.InputSystem;

public sealed class A4BellLauncher : MonoBehaviour
{
    [SerializeField] private Rigidbody ball;
    [SerializeField, Min(0.1f)] private float launchImpulse = 7f;
    [SerializeField] private Vector3 launchDirection = Vector3.forward;
    private bool launched;

    public void Configure(Rigidbody ballBody) => ball = ballBody;

    private void Start()
    {
        if (ball == null) { Debug.LogError("A4 Bell ball is missing!"); enabled = false; return; }
        ball.isKinematic = true;
        ball.useGravity = false;
        Debug.Log("Physics demo ready. Press F!");
    }

    private void Update()
    {
        if (launched || Keyboard.current == null || !Keyboard.current.fKey.wasPressedThisFrame) return;
        // A free cursor means the player is typing or in a menu (F is a Hebrew letter key).
        if (Cursor.lockState != CursorLockMode.Locked) return;
        launched = true;
        ball.isKinematic = false;
        ball.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        ball.AddForce(launchDirection.normalized * launchImpulse, ForceMode.Impulse);
        Debug.Log("BALL LAUNCHED!");
    }
}
