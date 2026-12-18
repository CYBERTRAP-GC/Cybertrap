namespace Cybertrap.Core.Commands
{
    /// <summary>The submitting side of the command bus: all that a simulation system needs (the scenario acts as the system).</summary>
    public interface ICommandSubmitter
    {
        SubmitResult Submit(Actor actor, ICommand command);
    }
}
