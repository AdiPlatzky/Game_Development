using System;
using UnityEngine;

public sealed class A4BellCollision : MonoBehaviour
{
    [SerializeField] private Rigidbody expectedBall;
    [SerializeField] private A4PuzzleState puzzle;
    [SerializeField] private string clueId = "bell";
    [SerializeField, TextArea] private string clueDescription =
        "When the alarm rang, one passerby grabbed his hat in panic.";
    private bool rang;
    public event Action<float, int> BellRang;

    public void Configure(Rigidbody ball, A4PuzzleState owner)
    {
        expectedBall = ball;
        puzzle = owner;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (rang || expectedBall == null || collision.rigidbody != expectedBall) return;
        rang = true;
        float speed = collision.relativeVelocity.magnitude;
        int contacts = collision.contactCount;
        Debug.Log($"BELL HIT! Impact speed: {speed:F2} | Contact points: {contacts}");
        expectedBall.useGravity = true;
        BellRang?.Invoke(speed, contacts);
        if (puzzle != null)
            puzzle.RegisterClue(clueId, clueDescription);
    }
}
