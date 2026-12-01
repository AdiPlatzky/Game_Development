using System.Collections;
using UnityEngine;

/// <summary>Makes a suspect grab for the hat when the alarm bell rings.</summary>
public sealed class A4SuspectReaction : MonoBehaviour
{
    [SerializeField] private A4BellCollision bell;
    [SerializeField] private Transform arm;
    [SerializeField] private Transform hat;
    [SerializeField] private Vector3 raisedArmAngles = new Vector3(0f, 0f, 155f);
    [SerializeField, Min(0.05f)] private float raiseDuration = 0.35f;
    [SerializeField, Min(0f)] private float shakeDuration = 2.5f;
    [SerializeField, Min(0f)] private float shakeAngle = 9f;

    public void Configure(A4BellCollision alarm, Transform armPivot, Transform hatPivot, Vector3 raised)
    {
        bell = alarm;
        arm = armPivot;
        hat = hatPivot;
        raisedArmAngles = raised;
    }

    private void OnEnable()
    {
        if (bell != null) bell.BellRang += React;
    }

    private void OnDisable()
    {
        if (bell != null) bell.BellRang -= React;
    }

    private void React(float speed, int contacts) => StartCoroutine(GrabHat());

    private IEnumerator GrabHat()
    {
        Quaternion start = arm.localRotation;
        Quaternion target = Quaternion.Euler(raisedArmAngles);
        for (float t = 0f; t < raiseDuration; t += Time.deltaTime)
        {
            arm.localRotation = Quaternion.Slerp(start, target, t / raiseDuration);
            yield return null;
        }
        arm.localRotation = target;

        Quaternion rest = hat.localRotation;
        for (float t = 0f; t < shakeDuration; t += Time.deltaTime)
        {
            hat.localRotation = rest * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 28f) * shakeAngle);
            yield return null;
        }
        hat.localRotation = rest;
    }
}
