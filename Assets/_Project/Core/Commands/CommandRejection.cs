namespace Cybertrap.Core.Commands
{
    /// <summary>Why a command was refused. A code, never a text: the screen picks the wording from its text table.</summary>
    public enum CommandRejection
    {
        None,
        UnknownCommand,
        NotAllowed,
        InvalidArgument,
    }
}
