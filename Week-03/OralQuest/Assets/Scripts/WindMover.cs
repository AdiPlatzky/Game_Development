using UnityEngine;
using System;

public class WindMover : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private Rigidbody rb;
    private GameObject target;
    private Action<bool> onFinished;
    private bool finished;
    private float elapsedTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(GameObject dust, Action<bool> callback)
    {
        target = dust;
        onFinished = callback;
    }

    void FixedUpdate()
    {
        if (finished)
            return;

        elapsedTime += Time.fixedDeltaTime;

        if (target == null || elapsedTime >= 3f)
        {
            Finish(false);
            return;
        }

        Vector3 nextPosition = Vector3.MoveTowards(
            rb.position,
            target.transform.position,
            speed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);
    }

    void OnTriggerEnter(Collider other)
    {
        if (finished || other.gameObject != target)
            return;

        Destroy(target);
        Finish(true);
    }

    private void Finish(bool success)
    {
        finished = true;
        onFinished?.Invoke(success);
        Destroy(gameObject);
    }
}
