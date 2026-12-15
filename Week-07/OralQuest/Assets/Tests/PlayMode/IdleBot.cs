/// <summary>The player who does nothing at all. Used by the smoke test.</summary>
public sealed class IdleBot : IPlayerBot
{
    public string Name => "Idle";
    public RepetitionTally Tally => null;

    public void Tick(GameSession session, float deltaSeconds)
    {
    }
}
