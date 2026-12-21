using System;
using System.Collections.Generic;
using Cybertrap.Core.Commands;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Commands
{
    /// <summary>The bus has no randomness, so there is no seed: the same calls always give the same journal.</summary>
    public sealed class CommandBusTests
    {
        private const string AddId = "test.add";
        private const string NoteId = "test.note";

        private sealed class AddCommand : ICommand
        {
            public AddCommand(int amount, int durationGameSeconds = 0)
            {
                Amount = amount;
                DurationGameSeconds = durationGameSeconds;
            }

            public int Amount { get; }

            public string TypeId => AddId;

            public int DurationGameSeconds { get; }

            public static AddCommand From(CommandArguments arguments)
            {
                return new AddCommand(arguments.GetInt("amount"));
            }

            public void WriteArguments(CommandArguments arguments)
            {
                arguments.Add("amount", Amount);
            }
        }

        private sealed class NoteCommand : ICommand
        {
            public string TypeId => NoteId;

            public int DurationGameSeconds => 0;

            public void WriteArguments(CommandArguments arguments)
            {
            }
        }

        private sealed class UnregisteredCommand : ICommand
        {
            public string TypeId => "test.unregistered";

            public int DurationGameSeconds => 0;

            public void WriteArguments(CommandArguments arguments)
            {
            }
        }

        private sealed class DenyRule : ICommandRule
        {
            private readonly ActorRole _denied;
            private readonly CommandRejection _answer;

            public DenyRule(ActorRole denied, CommandRejection answer = CommandRejection.NotAllowed)
            {
                _denied = denied;
                _answer = answer;
            }

            public CommandRejection Check(Actor actor, ICommand command)
            {
                return actor.Role == _denied ? _answer : CommandRejection.None;
            }
        }

        private static readonly Actor Player = new Actor(ActorRole.SystemsAdmin, "p1");

        private long _steps;
        private int _total;
        private int _notes;

        private CommandBus MakeBus()
        {
            _steps = 0;
            _total = 0;
            _notes = 0;
            var bus = new CommandBus(() => _steps);
            bus.Register(AddId, AddCommand.From, command => _total += command.Amount);
            bus.Register(NoteId, arguments => new NoteCommand(), command => _notes++);
            return bus;
        }

        [Test]
        public void Submit_KnownCommand_IsQueuedAndNotRunYet()
        {
            CommandBus bus = MakeBus();

            SubmitResult result = bus.Submit(Player, new AddCommand(5));

            Assert.That(result.IsAccepted, Is.True);
            Assert.That(result.Sequence, Is.EqualTo(1));
            Assert.That(bus.PendingCount, Is.EqualTo(1));
            Assert.That(_total, Is.EqualTo(0));
            Assert.That(bus.Journal, Is.Empty);
        }

        [Test]
        public void ExecutePending_RunsCommandsOldestFirstAndJournalsThem()
        {
            CommandBus bus = MakeBus();
            bus.Submit(Player, new AddCommand(5));
            bus.Submit(Player, new NoteCommand());
            bus.Submit(Player, new AddCommand(7));

            int ran = bus.ExecutePending();

            Assert.That(ran, Is.EqualTo(3));
            Assert.That(_total, Is.EqualTo(12));
            Assert.That(_notes, Is.EqualTo(1));
            Assert.That(bus.PendingCount, Is.EqualTo(0));
            Assert.That(bus.Journal, Has.Count.EqualTo(3));
            Assert.That(bus.Journal[0].TypeId, Is.EqualTo(AddId));
            Assert.That(bus.Journal[1].TypeId, Is.EqualTo(NoteId));
            Assert.That(bus.Journal[2].TypeId, Is.EqualTo(AddId));
        }

        [Test]
        public void ExecutePending_Journal_RecordsStepActorSequenceAndArguments()
        {
            CommandBus bus = MakeBus();
            _steps = 42;
            var actor = new Actor(ActorRole.NetworkAdmin, "player-2");
            bus.Submit(actor, new AddCommand(9));
            _steps = 43;

            bus.ExecutePending();

            CommandRecord record = bus.Journal[0];
            Assert.That(record.Step, Is.EqualTo(43), "the step is the one completed when the command runs");
            Assert.That(record.Sequence, Is.EqualTo(1));
            Assert.That(record.Actor.Role, Is.EqualTo(ActorRole.NetworkAdmin));
            Assert.That(record.Actor.PlayerId, Is.EqualTo("player-2"));
            Assert.That(record.DurationGameSeconds, Is.EqualTo(0));
            Assert.That(record.Arguments, Has.Count.EqualTo(1));
            Assert.That(record.Arguments[0].Key, Is.EqualTo("amount"));
            Assert.That(record.Arguments[0].Value, Is.EqualTo("9"));
        }

        [Test]
        public void ExecutePending_SequenceKeepsCountingAcrossCalls()
        {
            CommandBus bus = MakeBus();
            bus.Submit(Player, new NoteCommand());
            bus.ExecutePending();
            bus.Submit(Player, new NoteCommand());
            bus.ExecutePending();

            Assert.That(bus.Journal[0].Sequence, Is.EqualTo(1));
            Assert.That(bus.Journal[1].Sequence, Is.EqualTo(2));
        }

        [Test]
        public void ExecutePending_NothingQueued_DoesNothing()
        {
            CommandBus bus = MakeBus();

            Assert.That(bus.ExecutePending(), Is.EqualTo(0));
            Assert.That(bus.Journal, Is.Empty);
        }

        [Test]
        public void Submit_CommandKindNotRegistered_IsRejected()
        {
            CommandBus bus = MakeBus();

            SubmitResult result = bus.Submit(Player, new UnregisteredCommand());

            Assert.That(result.IsAccepted, Is.False);
            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.UnknownCommand));
            Assert.That(result.Sequence, Is.EqualTo(0));
            Assert.That(bus.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Submit_NegativeDuration_IsRejected()
        {
            CommandBus bus = MakeBus();

            SubmitResult result = bus.Submit(Player, new AddCommand(1, durationGameSeconds: -1));

            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.InvalidArgument));
        }

        [Test]
        public void Submit_Null_Throws()
        {
            CommandBus bus = MakeBus();

            Assert.Throws<ArgumentNullException>(() => bus.Submit(Player, null));
        }

        [Test]
        public void Submit_RuleRefuses_IsRejectedWithItsReasonAndNothingIsQueued()
        {
            CommandBus bus = MakeBus();
            bus.AddRule(new DenyRule(ActorRole.SocAnalyst));

            SubmitResult denied = bus.Submit(new Actor(ActorRole.SocAnalyst, "p3"), new AddCommand(1));
            SubmitResult allowed = bus.Submit(Player, new AddCommand(1));

            Assert.That(denied.Rejection, Is.EqualTo(CommandRejection.NotAllowed));
            Assert.That(allowed.IsAccepted, Is.True);
            Assert.That(bus.PendingCount, Is.EqualTo(1));
        }

        [Test]
        public void Submit_RejectedCommands_DoNotConsumeASequenceNumber()
        {
            CommandBus bus = MakeBus();
            bus.AddRule(new DenyRule(ActorRole.SocAnalyst));
            bus.Submit(new Actor(ActorRole.SocAnalyst, null), new NoteCommand());

            SubmitResult accepted = bus.Submit(Player, new NoteCommand());

            Assert.That(accepted.Sequence, Is.EqualTo(1));
        }

        [Test]
        public void Check_SeveralRules_TheFirstRefusalWins()
        {
            CommandBus bus = MakeBus();
            bus.AddRule(new DenyRule(ActorRole.SocAnalyst, CommandRejection.InvalidArgument));
            bus.AddRule(new DenyRule(ActorRole.SocAnalyst, CommandRejection.NotAllowed));

            CommandRejection rejection = bus.Check(new Actor(ActorRole.SocAnalyst, null), new NoteCommand());

            Assert.That(rejection, Is.EqualTo(CommandRejection.InvalidArgument));
        }

        [Test]
        public void Check_DoesNotQueueAnything()
        {
            CommandBus bus = MakeBus();

            CommandRejection rejection = bus.Check(Player, new AddCommand(1));

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
            Assert.That(bus.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void ExecutePending_CommandSubmittedByAHandler_WaitsForTheNextCall()
        {
            var steps = 0L;
            var bus = new CommandBus(() => steps);
            int runs = 0;
            bus.Register(NoteId, arguments => new NoteCommand(), command =>
            {
                runs++;
                if (runs == 1)
                {
                    bus.Submit(Player, new NoteCommand());
                }
            });
            bus.Submit(Player, new NoteCommand());

            int first = bus.ExecutePending();
            int second = bus.ExecutePending();

            Assert.That(first, Is.EqualTo(1));
            Assert.That(second, Is.EqualTo(1));
            Assert.That(runs, Is.EqualTo(2));
        }

        [Test]
        public void ExecutePending_HandlerThrows_TheCommandIsJournaledAndTheOthersStayQueued()
        {
            var bus = new CommandBus(() => 0);
            bus.Register(NoteId, arguments => new NoteCommand(), command => throw new InvalidOperationException("boom"));
            bus.Register(AddId, AddCommand.From, command => { });
            bus.Submit(Player, new NoteCommand());
            bus.Submit(Player, new AddCommand(1));

            Assert.Throws<InvalidOperationException>(() => bus.ExecutePending());

            Assert.That(bus.Journal, Has.Count.EqualTo(1));
            Assert.That(bus.PendingCount, Is.EqualTo(1));
            Assert.DoesNotThrow(() => bus.ExecutePending());
            Assert.That(bus.Journal, Has.Count.EqualTo(2));
        }

        [Test]
        public void Register_SameKindTwice_Throws()
        {
            CommandBus bus = MakeBus();

            Assert.Throws<ArgumentException>(() => bus.Register(AddId, AddCommand.From, command => { }));
        }

        [Test]
        public void Register_InvalidArguments_Throw()
        {
            CommandBus bus = MakeBus();

            Assert.Throws<ArgumentException>(() => bus.Register("", AddCommand.From, command => { }));
            Assert.Throws<ArgumentNullException>(() => bus.Register<AddCommand>("test.x", null, command => { }));
            Assert.Throws<ArgumentNullException>(() => bus.Register("test.x", AddCommand.From, null));
            Assert.Throws<ArgumentNullException>(() => bus.AddRule(null));
            Assert.Throws<ArgumentNullException>(() => new CommandBus(null));
        }

        [Test]
        public void TryCreate_RecordOfARegisteredKind_RebuildsTheCommand()
        {
            CommandBus bus = MakeBus();
            bus.Submit(Player, new AddCommand(11));
            bus.ExecutePending();

            bool created = bus.TryCreate(bus.Journal[0], out ICommand command);

            Assert.That(created, Is.True);
            Assert.That(command, Is.TypeOf<AddCommand>());
            Assert.That(((AddCommand)command).Amount, Is.EqualTo(11));
        }

        [Test]
        public void TryCreate_UnknownKindOrBadArguments_ReturnsFalse()
        {
            CommandBus bus = MakeBus();
            var unknown = new CommandRecord(1, 0, Player, "test.nope", 0, new CommandArgument[0]);
            var missing = new CommandRecord(2, 0, Player, AddId, 0, new CommandArgument[0]);
            var notANumber = new CommandRecord(3, 0, Player, AddId, 0, new[] { new CommandArgument("amount", "x") });
            var noType = new CommandRecord(4, 0, Player, null, 0, new CommandArgument[0]);

            Assert.That(bus.TryCreate(unknown, out ICommand a), Is.False);
            Assert.That(bus.TryCreate(missing, out ICommand b), Is.False);
            Assert.That(bus.TryCreate(notANumber, out ICommand c), Is.False);
            Assert.That(bus.TryCreate(noType, out ICommand d), Is.False);
            Assert.That(new[] { a, b, c, d }, Is.All.Null);
        }

        [Test]
        public void Replay_JournalRecordsRunThroughAFreshBus_GiveTheSameResult()
        {
            CommandBus original = MakeBus();
            original.Submit(Player, new AddCommand(3));
            original.Submit(Player, new AddCommand(4));
            original.ExecutePending();
            int expected = _total;

            CommandBus replay = MakeBus();
            foreach (CommandRecord record in original.Journal)
            {
                Assert.That(replay.TryCreate(record, out ICommand command), Is.True);
                replay.Submit(record.Actor, command);
            }

            replay.ExecutePending();

            Assert.That(_total, Is.EqualTo(expected), "the replay bus ran the same commands");
            Assert.That(replay.Journal, Has.Count.EqualTo(2));
        }
    }
}
