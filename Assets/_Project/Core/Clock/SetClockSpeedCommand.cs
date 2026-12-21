using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Clock
{
    /// <summary>Picks one of the speed levels of clock.json.</summary>
    public sealed class SetClockSpeedCommand : ICommand
    {
        public const string Id = "clock.set-speed";
        public const string SpeedLevelIndexKey = "speedLevelIndex";

        public SetClockSpeedCommand(int speedLevelIndex)
        {
            SpeedLevelIndex = speedLevelIndex;
        }

        public int SpeedLevelIndex { get; }

        public string TypeId => Id;

        public int DurationGameSeconds => 0;

        public static SetClockSpeedCommand From(CommandArguments arguments)
        {
            return new SetClockSpeedCommand(arguments.GetInt(SpeedLevelIndexKey));
        }

        public void WriteArguments(CommandArguments arguments)
        {
            arguments.Add(SpeedLevelIndexKey, SpeedLevelIndex);
        }
    }
}
