using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Randomness;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// A small stand-in for the game session: a clock, a command bus, a seeded generator and the
    /// simulation loop that links them, to try the commands by hand. The real session will build the
    /// same parts and call the same loop each frame.
    /// </summary>
    internal sealed class CommandSandbox
    {
        private const string PlayerId = "devtools-player";
        private const string TrainerId = "devtools-trainer";
        private const int JournalLines = 5;

        private readonly EventBus _events;
        private readonly HostAutomaton _automaton;
        private readonly List<string> _journalLines = new List<string>();

        public CommandSandbox(ClockSettings settings, EventBus events, ulong seed)
        {
            _events = events;
            Seed = seed;
            Clock = new GameClock(settings);
            Random = new SimRandom(seed);
            Hosts = new HostTable(SandboxOutbreakSystem.HostCount);
            _automaton = new HostAutomaton(Hosts, events);
            BuildBusAndLoop();
        }

        public ulong Seed { get; }

        public SimRandom Random { get; }

        public GameClock Clock { get; }

        public HostTable Hosts { get; }

        public CommandBus Commands { get; private set; }

        public SimulationLoop Loop { get; private set; }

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
                BuildBusAndLoop();
            }
        }

        public void Submit(ICommand command)
        {
            SubmitResult result = Commands.Submit(CurrentActor, command);
            LastResult = result.IsAccepted
                ? $"{command.TypeId}: accepted (#{result.Sequence})"
                : $"{command.TypeId}: rejected, {result.Rejection}";
        }

        /// <summary>One frame of the simulation loop: queued commands, the steps that are due, the events of each step.</summary>
        public void Tick(float realSeconds)
        {
            Loop.RunFrame(realSeconds);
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

        // The rights are set when the clock commands are registered, so a new mode means a new bus and a loop on it.
        private void BuildBusAndLoop()
        {
            Commands = new CommandBus(() => Clock.StepCount);
            ClockCommands.Register(Commands, Clock, IsTeamMode);
            Loop = new SimulationLoop(Clock, Commands, _events, Random);
            Loop.AddSystem(SimulationPhase.Propagation, new SandboxOutbreakSystem(_automaton));
            LastResult = string.Empty;
        }
    }
}
