using UnityEngine;

/// <summary>Where the yard reads the mouth from. The game does not care who produces the values.</summary>
public abstract class MouthSignalSource : MonoBehaviour
{
    public abstract MouthSignal Read();
}
