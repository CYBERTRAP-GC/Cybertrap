namespace Cybertrap.Core.Commands
{
    /// <summary>
    /// A request to change the game. Every change, from a player or from the scenario, is a
    /// command submitted to the <see cref="CommandBus"/>: one place to check rights, log decisions
    /// and send them over the network. A command is a small immutable object that holds only data.
    /// </summary>
    public interface ICommand
    {
        /// <summary>Stable name of the command kind, written in saves and network messages (for example "clock.pause").</summary>
        string TypeId { get; }

        /// <summary>
        /// How long the action takes, in game seconds. 0 means it applies at once, which is the only
        /// value until the action queue arrives (T060).
        /// </summary>
        int DurationGameSeconds { get; }

        /// <summary>Writes what is needed to rebuild this command with the factory registered for its TypeId.</summary>
        void WriteArguments(CommandArguments arguments);
    }
}
