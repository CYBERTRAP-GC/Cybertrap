using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Clock
{
    /// <summary>Rights and argument checks of the clock commands.</summary>
    internal sealed class ClockCommandRule : ICommandRule
    {
        private readonly GameClock _clock;
        private readonly bool _restrictPauseToTrainer;

        public ClockCommandRule(GameClock clock, bool restrictPauseToTrainer)
        {
            _clock = clock;
            _restrictPauseToTrainer = restrictPauseToTrainer;
        }

        public CommandRejection Check(Actor actor, ICommand command)
        {
            switch (command)
            {
                case PauseClockCommand _:
                case ResumeClockCommand _:
                    return MayControlPause(actor) ? CommandRejection.None : CommandRejection.NotAllowed;
                case SetClockSpeedCommand speed:
                    return IsKnownLevel(speed.SpeedLevelIndex) ? CommandRejection.None : CommandRejection.InvalidArgument;
                default:
                    return CommandRejection.None;
            }
        }

        private bool MayControlPause(Actor actor)
        {
            return !_restrictPauseToTrainer || actor.Role == ActorRole.Trainer || actor.Role == ActorRole.System;
        }

        private bool IsKnownLevel(int index)
        {
            return index >= 0 && index < _clock.Settings.SpeedLevels.Count;
        }
    }
}
