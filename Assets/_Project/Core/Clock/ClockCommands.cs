using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Clock
{
    /// <summary>
    /// Plugs the game clock into the command bus: pause, resume and speed change are commands like
    /// any other action, so they are logged and can be refused by rights.
    /// </summary>
    public static class ClockCommands
    {
        /// <param name="bus">The bus to register the clock commands on.</param>
        /// <param name="clock">The clock they control.</param>
        /// <param name="restrictPauseToTrainer">
        /// True in team mode: only the trainer (and the system) may pause and resume (ADR 0003).
        /// In solo play the player may. Speed changes are not restricted, the record does not cover them.
        /// </param>
        public static void Register(CommandBus bus, GameClock clock, bool restrictPauseToTrainer)
        {
            bus.AddRule(new ClockCommandRule(clock, restrictPauseToTrainer));
            bus.Register(PauseClockCommand.Id, arguments => new PauseClockCommand(), command => clock.Pause());
            bus.Register(ResumeClockCommand.Id, arguments => new ResumeClockCommand(), command => clock.Resume());
            bus.Register(SetClockSpeedCommand.Id, SetClockSpeedCommand.From, command => clock.SetSpeedLevel(command.SpeedLevelIndex));
        }
    }
}
