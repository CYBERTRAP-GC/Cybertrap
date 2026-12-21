using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Clock
{
    /// <summary>Lets the game clock run again, at the speed level it had.</summary>
    public sealed class ResumeClockCommand : ICommand
    {
        public const string Id = "clock.resume";

        public string TypeId => Id;

        public int DurationGameSeconds => 0;

        public void WriteArguments(CommandArguments arguments)
        {
        }
    }
}
