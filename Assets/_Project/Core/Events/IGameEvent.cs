namespace Cybertrap.Core.Events
{
    /// <summary>
    /// Marks a type as something that happened in the game. Events are read-only structs (no
    /// allocation per event) and say what changed, never what to do about it. The simulation
    /// publishes them, screens, the economy and the recorder listen.
    /// </summary>
    public interface IGameEvent
    {
    }
}
