using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Clock
{
    /// <summary>Freezes the game clock. In team mode only the trainer may (ADR 0003).</summary>
    public sealed class PauseClockCommand : ICommand
    {
        public const string Id = "clock.pause";

        public string TypeId => Id;

        public int DurationGameSeconds => 0;

        public void WriteArguments(CommandArguments arguments)
        {
        }
    }
}
