
using UnityEngine;

public class BellCollisionDetector : MonoBehaviour
{
    private Rigidbody expectedBall;
    private bool wasHit;

    public void SetBall(Rigidbody ball)
    {
        expectedBall = ball;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (wasHit || expectedBall == null ||
            collision.gameObject != expectedBall.gameObject)
            return;

        wasHit = true;

        Debug.Log(
            "BELL HIT! Impact speed: " +
            collision.relativeVelocity.magnitude.ToString("F2") +
            " | Contact points: " + collision.contactCount
        );

        expectedBall.useGravity = true;
    }
}
