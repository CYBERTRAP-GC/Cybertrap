using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Commands
{
    /// <summary>
    /// The only way to change the game. A screen submits a command with its actor; the bus checks it
    /// at once (known kind, rules) and queues it. Once per frame the session loop calls
    /// <see cref="ExecutePending"/>, before it runs the simulation steps of that frame: the commands
    /// run in submission order, each is dated with the number of completed steps and written to the
    /// journal. Running them there, never inside a step, keeps a step in progress undisturbed, and
    /// lets a paused clock still be resumed (no step is needed for a command to run).
    /// </summary>
    public sealed class CommandBus : ICommandSubmitter
    {
        private readonly Func<long> _completedSteps;

        // Lookup only, never enumerated.
        private readonly Dictionary<string, Registration> _registrations = new Dictionary<string, Registration>();
        private readonly List<ICommandRule> _rules = new List<ICommandRule>();
        private readonly List<PendingCommand> _pending = new List<PendingCommand>();
        private readonly List<CommandRecord> _journal = new List<CommandRecord>();
        private long _nextSequence = 1;

        /// <param name="completedSteps">Gives the number of simulation steps completed (the clock's StepCount).</param>
        public CommandBus(Func<long> completedSteps)
        {
            _completedSteps = completedSteps ?? throw new ArgumentNullException(nameof(completedSteps));
        }

        /// <summary>Commands accepted and not yet run.</summary>
        public int PendingCount => _pending.Count;

        /// <summary>Every command that ran, in order. This is what a save, a replay and the debrief read.</summary>
        public IReadOnlyList<CommandRecord> Journal => _journal;

        /// <summary>The number the next accepted command gets.</summary>
        public long NextSequence => _nextSequence;

        /// <summary>Takes back the journal of a snapshot. The commands still queued belong to the game left behind.</summary>
        public void Restore(IReadOnlyList<CommandRecord> journal, long nextSequence)
        {
            if (journal == null)
            {
                throw new ArgumentNullException(nameof(journal));
            }

            long last = journal.Count > 0 ? journal[journal.Count - 1].Sequence : 0;
            if (nextSequence <= last)
            {
                throw new ArgumentException("the next number must come after the journal", nameof(nextSequence));
            }

            _pending.Clear();
            _journal.Clear();
            _journal.AddRange(journal);
            _nextSequence = nextSequence;
        }

        /// <summary>Declares a kind of command: how to rebuild it from its arguments, and what running it does.</summary>
        public void Register<T>(string typeId, Func<CommandArguments, T> factory, Action<T> handler) where T : class, ICommand
        {
            if (string.IsNullOrEmpty(typeId))
            {
                throw new ArgumentException("a command kind needs a TypeId", nameof(typeId));
            }

            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (_registrations.ContainsKey(typeId))
            {
                throw new ArgumentException($"command kind '{typeId}' is already registered", nameof(typeId));
            }

            _registrations.Add(typeId, new Registration(arguments => factory(arguments), command => handler((T)command)));
        }

        /// <summary>Adds a check. Rules run in the order they were added, the first refusal wins.</summary>
        public void AddRule(ICommandRule rule)
        {
            _rules.Add(rule ?? throw new ArgumentNullException(nameof(rule)));
        }

        /// <summary>Whether this actor could submit this command now. A screen uses it to grey a button out.</summary>
        public CommandRejection Check(Actor actor, ICommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (string.IsNullOrEmpty(command.TypeId) || !_registrations.ContainsKey(command.TypeId))
            {
                return CommandRejection.UnknownCommand;
            }

            if (command.DurationGameSeconds < 0)
            {
                return CommandRejection.InvalidArgument;
            }

            for (int i = 0; i < _rules.Count; i++)
            {
                CommandRejection rejection = _rules[i].Check(actor, command);
                if (rejection != CommandRejection.None)
                {
                    return rejection;
                }
            }

            return CommandRejection.None;
        }

        /// <summary>Checks the command and, if it is allowed, queues it. Nothing changes in the game yet.</summary>
        public SubmitResult Submit(Actor actor, ICommand command)
        {
            CommandRejection rejection = Check(actor, command);
            if (rejection != CommandRejection.None)
            {
                return SubmitResult.Rejected(rejection);
            }

            long sequence = _nextSequence++;
            _pending.Add(new PendingCommand(sequence, actor, command));
            return SubmitResult.Accepted(sequence);
        }

        /// <summary>
        /// Runs the queued commands, oldest first, and returns how many ran. A command submitted while
        /// they run waits for the next call. If a handler throws, that command stays in the journal,
        /// the ones after it stay queued, and the exception goes to the caller.
        /// </summary>
        public int ExecutePending()
        {
            int count = _pending.Count;
            long step = _completedSteps();
            int taken = 0;
            try
            {
                while (taken < count)
                {
                    PendingCommand pending = _pending[taken++];
                    Execute(pending, step);
                }
            }
            finally
            {
                _pending.RemoveRange(0, taken);
            }

            return count;
        }

        /// <summary>Rebuilds the command of a saved or received record, or says it cannot (unknown kind, bad arguments).</summary>
        public bool TryCreate(CommandRecord record, out ICommand command)
        {
            command = null;
            if (record.TypeId == null || !_registrations.TryGetValue(record.TypeId, out Registration registration))
            {
                return false;
            }

            try
            {
                command = registration.Factory(new CommandArguments(record.Arguments ?? new CommandArgument[0]));
            }
            catch (ArgumentException)
            {
                return false;
            }

            return command != null;
        }

        private void Execute(PendingCommand pending, long step)
        {
            ICommand command = pending.Command;
            var arguments = new CommandArguments();
            command.WriteArguments(arguments);
            _journal.Add(new CommandRecord(
                pending.Sequence, step, pending.Actor, command.TypeId, command.DurationGameSeconds, arguments.Entries));
            _registrations[command.TypeId].Handler(command);
        }

        private sealed class Registration
        {
            public Registration(Func<CommandArguments, ICommand> factory, Action<ICommand> handler)
            {
                Factory = factory;
                Handler = handler;
            }

            public Func<CommandArguments, ICommand> Factory { get; }

            public Action<ICommand> Handler { get; }
        }

        private readonly struct PendingCommand
        {
            public PendingCommand(long sequence, Actor actor, ICommand command)
            {
                Sequence = sequence;
                Actor = actor;
                Command = command;
            }

            public long Sequence { get; }

            public Actor Actor { get; }

            public ICommand Command { get; }
        }
    }
}
