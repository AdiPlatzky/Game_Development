using UnityEngine;

/// <summary>Opens or continues the visit of this part of the day.</summary>
public class YardBootstrap : MonoBehaviour
{
    [SerializeField] private YardSession session;

    // Start runs after every view has subscribed to the session in OnEnable.
    private void Start() =>
        session.Resume(YardStore.Load(), TherapistStore.LoadSettings(), VisitSlot.Key(System.DateTime.Now));
}
