namespace Cybertrap.Core.Commands
{
    /// <summary>A check made before a command is accepted (rights, valid arguments, state of the game).</summary>
    public interface ICommandRule
    {
        /// <returns><see cref="CommandRejection.None"/> when the command may go ahead.</returns>
        CommandRejection Check(Actor actor, ICommand command);
    }
}
