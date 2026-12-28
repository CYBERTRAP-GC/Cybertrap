namespace Cybertrap.Core.Commands
{
    /// <summary>
    /// Where a screen sends its commands, and asks beforehand whether one would be taken. The command
    /// bus of the game on this machine, or the line to the host that runs it.
    /// </summary>
    public interface ICommandChannel : ICommandSubmitter
    {
        CommandRejection Check(Actor actor, ICommand command);
    }
}
