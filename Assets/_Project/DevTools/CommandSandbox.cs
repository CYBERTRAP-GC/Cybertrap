using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// A small stand-in for the game session: a clock, a command bus and the frame loop that links
    /// them, to try the commands by hand. The real session will do the same three things in the
    /// same order each frame: run the queued commands, advance the clock, flush the events.
    /// </summary>
    internal sealed class CommandSandbox
    {
        private const string PlayerId = "devtools-player";
        private const string TrainerId = "devtools-trainer";
        private const int JournalLines = 5;

        private readonly ClockSettings _settings;
        private readonly List<string> _journalLines = new List<string>();

        public CommandSandbox(ClockSettings settings)
        {
            _settings = settings;
            Clock = new GameClock(settings);
            BuildBus();
        }

        public GameClock Clock { get; }

        public CommandBus Commands { get; private set; }

        public bool IsTeamMode { get; private set; }

        public bool ActsAsTrainer { get; set; }

        public string LastResult { get; private set; } = string.Empty;

        public Actor CurrentActor => ActsAsTrainer
            ? new Actor(ActorRole.Trainer, TrainerId)
            : new Actor(ActorRole.SystemsAdmin, PlayerId);

        /// <summary>Changing the mode rebuilds the bus (the rights are set when the clock commands are registered), which empties its journal.</summary>
        public void SetTeamMode(bool teamMode)
        {
            if (teamMode != IsTeamMode)
            {
                IsTeamMode = teamMode;
                BuildBus();
            }
        }

        public void Submit(ICommand command)
        {
            SubmitResult result = Commands.Submit(CurrentActor, command);
            LastResult = result.IsAccepted
                ? $"{command.TypeId}: accepted (#{result.Sequence})"
                : $"{command.TypeId}: rejected, {result.Rejection}";
        }

        /// <summary>One frame: the queued commands run first, then the clock advances and each step ends with an event flush.</summary>
        public void Tick(float realSeconds, EventBus events)
        {
            Commands.ExecutePending();
            int steps = Clock.Advance(realSeconds);
            for (int i = 1; i <= steps; i++)
            {
                events.Flush(Clock.StepCount - steps + i);
            }
        }

        public IReadOnlyList<string> JournalTail()
        {
            _journalLines.Clear();
            IReadOnlyList<CommandRecord> journal = Commands.Journal;
            for (int i = System.Math.Max(0, journal.Count - JournalLines); i < journal.Count; i++)
            {
                CommandRecord record = journal[i];
                _journalLines.Add($"#{record.Sequence} step {record.Step} {record.Actor.Role} {record.TypeId}{Format(record.Arguments)}");
            }

            return _journalLines;
        }

        private static string Format(IReadOnlyList<CommandArgument> arguments)
        {
            var text = new System.Text.StringBuilder();
            foreach (CommandArgument argument in arguments)
            {
                text.Append(' ').Append(argument.Key).Append('=').Append(argument.Value);
            }

            return text.ToString();
        }

        private void BuildBus()
        {
            Commands = new CommandBus(() => Clock.StepCount);
            ClockCommands.Register(Commands, Clock, IsTeamMode);
            LastResult = string.Empty;
        }
    }
}
