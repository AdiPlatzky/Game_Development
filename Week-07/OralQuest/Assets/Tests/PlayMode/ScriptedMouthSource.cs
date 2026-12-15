/// <summary>A mouth the test can set. The game reads it exactly like the webcam tracker.</summary>
public class ScriptedMouthSource : MouthSignalSource
{
    public MouthSignal Signal;

    public override MouthSignal Read() => Signal;
}
