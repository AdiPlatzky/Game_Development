using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class WindMover : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 3f;
    [SerializeField, Min(0.1f)] private float travelTimeout = 3f;

    private Rigidbody rb;
    private GameObject target;
    private Action<bool> onFinished;
    private bool finished;
    private float elapsedTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(GameObject dust, Action<bool> callback)
    {
        target = dust;
        onFinished = callback;
        if (target == null || rb.isKinematic)
        {
            Finish(false);
            return;
        }

        Vector3 displacement = target.transform.position - rb.position;
        float distance = displacement.magnitude;
        if (distance <= Mathf.Epsilon)
        {
            Finish(false);
            return;
        }
        Vector3 direction = displacement / distance;

        // Check the path before applying force.
        Physics.SyncTransforms();
        if (!Physics.Raycast(rb.position, direction, out RaycastHit hit,
                distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            || hit.collider.gameObject != target)
        {
            Debug.LogWarning("Raycast: target not in clear path.", this);
            Finish(false);
            return;
        }

        Debug.Log("Raycast hit: " + hit.collider.name, this);
        // An instantaneous velocity change, independent of mass.
        rb.AddForce(direction * speed, ForceMode.VelocityChange);
    }

    private void FixedUpdate()
    {
        if (finished)
            return;

        elapsedTime += Time.fixedDeltaTime;
        if (target == null || elapsedTime >= travelTimeout)
            Finish(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (finished || collision.gameObject != target)
            return;

        Debug.Log($"Collision: {collision.gameObject.name}, relative speed: {collision.relativeVelocity.magnitude:F2}", this);
        if (collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            Debug.DrawRay(contact.point, contact.normal, Color.green, 1f);
        }
        Destroy(target);
        Finish(true);
    }

    private void Finish(bool success)
    {
        if (finished)
            return;
        finished = true;
        onFinished?.Invoke(success);
        Destroy(gameObject);
    }
}
