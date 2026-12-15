/// <summary>
/// A player that replaces the human. It is called once per frame and may act only through
/// the public entry points the UI also uses, and observe only public state and events.
/// </summary>
public interface IPlayerBot
{
    string Name { get; }

    /// <summary>Intended-versus-detected bookkeeping, or null for bots that have no face signal.</summary>
    RepetitionTally Tally { get; }

    void Tick(GameSession session, float deltaSeconds);
}
