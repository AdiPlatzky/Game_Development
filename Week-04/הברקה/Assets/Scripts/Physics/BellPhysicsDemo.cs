
using UnityEngine;
using UnityEngine.InputSystem;

public class BellPhysicsDemo : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float launchImpulse = 8f;
    [SerializeField] private float ballDistance = 2f;
    [SerializeField] private float bellDistance = 3.5f;

    private Rigidbody ball;
    private Vector3 launchDirection;
    private bool launched;

    private void Start()
    {
        if (playerCamera == null)
        {
            Debug.LogError("Player Camera is missing!");
            enabled = false;
            return;
        }

        launchDirection = playerCamera.forward;
        launchDirection.y = 0f;

        if (launchDirection.sqrMagnitude < 0.01f)
            launchDirection = Vector3.forward;

        launchDirection.Normalize();

        Vector3 origin = playerCamera.position;

        GameObject ballObject =
            GameObject.CreatePrimitive(PrimitiveType.Sphere);

        ballObject.name = "PhysicsBall";
        ballObject.transform.position =
            origin + launchDirection * ballDistance;
        ballObject.transform.localScale = Vector3.one * 0.5f;

        ball = ballObject.AddComponent<Rigidbody>();
        ball.mass = 1f;
        ball.useGravity = false;
        ball.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        GameObject bell =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        bell.name = "AlarmBell";
        bell.transform.position =
            origin + launchDirection * bellDistance;
        bell.transform.rotation =
            Quaternion.LookRotation(launchDirection);
        bell.transform.localScale =
            new Vector3(1f, 1.5f, 0.4f);

        BellCollisionDetector detector =
            bell.AddComponent<BellCollisionDetector>();

        detector.SetBall(ball);

        Debug.Log("Physics demo ready. Press F!");
    }

    private void Update()
    {
        if (launched || ball == null ||
            Keyboard.current == null ||
            !Keyboard.current.fKey.wasPressedThisFrame)
            return;

        launched = true;

        ball.AddForce(
            launchDirection * launchImpulse,
            ForceMode.Impulse
        );

        Debug.Log("BALL LAUNCHED!");
    }
}
