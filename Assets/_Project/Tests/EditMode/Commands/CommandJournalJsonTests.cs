using System.Collections.Generic;
using Cybertrap.Content.Commands;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Commands
{
    public sealed class CommandJournalJsonTests
    {
        private static CommandBus MakeBusWithClock(out GameClock clock)
        {
            clock = new GameClock(new ClockSettings(1, 10, new[] { 1.0, 2.0, 4.0 }, 0, 20));
            GameClock captured = clock;
            var bus = new CommandBus(() => captured.StepCount);
            ClockCommands.Register(bus, clock, restrictPauseToTrainer: false);
            return bus;
        }

        private static List<CommandRecord> ReadOk(string json)
        {
            bool ok = CommandJournalJson.TryRead(json, out List<CommandRecord> records, out string error);
            Assert.That(ok, Is.True, error);
            return records;
        }

        private static string ReadError(string json)
        {
            bool ok = CommandJournalJson.TryRead(json, out List<CommandRecord> records, out string error);
            Assert.That(ok, Is.False);
            Assert.That(records, Is.Null);
            return error;
        }

        private static string Wrap(string commandBody)
        {
            return "{\"schemaVersion\": 1, \"commands\": [" + commandBody + "]}";
        }

        private const string ValidRecord =
            "{\"sequence\": 1, \"step\": 5, \"role\": \"Trainer\", \"playerId\": \"t1\", \"type\": \"clock.pause\", "
            + "\"durationGameSeconds\": 0, \"arguments\": {}}";

        [Test]
        public void RoundTrip_Journal_ComesBackIdentical()
        {
            CommandBus bus = MakeBusWithClock(out GameClock clock);
            clock.Advance(1);
            bus.Submit(new Actor(ActorRole.Trainer, "t1"), new PauseClockCommand());
            bus.Submit(Actor.System, new SetClockSpeedCommand(2));
            bus.ExecutePending();

            List<CommandRecord> read = ReadOk(CommandJournalJson.Write(bus.Journal));

            Assert.That(read, Has.Count.EqualTo(2));
            for (int i = 0; i < read.Count; i++)
            {
                CommandRecord expected = bus.Journal[i];
                Assert.That(read[i].Sequence, Is.EqualTo(expected.Sequence));
                Assert.That(read[i].Step, Is.EqualTo(expected.Step));
                Assert.That(read[i].Actor.Role, Is.EqualTo(expected.Actor.Role));
                Assert.That(read[i].Actor.PlayerId, Is.EqualTo(expected.Actor.PlayerId));
                Assert.That(read[i].TypeId, Is.EqualTo(expected.TypeId));
                Assert.That(read[i].DurationGameSeconds, Is.EqualTo(expected.DurationGameSeconds));
                Assert.That(read[i].Arguments, Has.Count.EqualTo(expected.Arguments.Count));
            }

            Assert.That(read[1].Arguments[0].Key, Is.EqualTo("speedLevelIndex"));
            Assert.That(read[1].Arguments[0].Value, Is.EqualTo("2"));
        }

        [Test]
        public void RoundTrip_ThroughJson_ReplaysToTheSameClockState()
        {
            CommandBus bus = MakeBusWithClock(out GameClock original);
            bus.Submit(Actor.System, new SetClockSpeedCommand(2));
            bus.Submit(Actor.System, new PauseClockCommand());
            bus.ExecutePending();
            List<CommandRecord> read = ReadOk(CommandJournalJson.Write(bus.Journal));

            CommandBus replayBus = MakeBusWithClock(out GameClock replayed);
            foreach (CommandRecord record in read)
            {
                Assert.That(replayBus.TryCreate(record, out ICommand command), Is.True);
                replayBus.Submit(record.Actor, command);
            }

            replayBus.ExecutePending();

            Assert.That(replayed.SpeedLevelIndex, Is.EqualTo(original.SpeedLevelIndex));
            Assert.That(replayed.IsPaused, Is.EqualTo(original.IsPaused));
        }

        [Test]
        public void Write_EmptyJournal_IsAValidFile()
        {
            Assert.That(ReadOk(CommandJournalJson.Write(new CommandRecord[0])), Is.Empty);
        }

        [Test]
        public void Write_SystemActor_HasNoPlayerId()
        {
            var record = new CommandRecord(1, 0, Actor.System, "clock.pause", 0, new CommandArgument[0]);

            List<CommandRecord> read = ReadOk(CommandJournalJson.Write(new[] { record }));

            Assert.That(read[0].Actor.PlayerId, Is.Null);
            Assert.That(read[0].Actor.Role, Is.EqualTo(ActorRole.System));
        }

        [Test]
        public void TryRead_ValidRecord_ReadsEveryField()
        {
            CommandRecord record = ReadOk(Wrap(ValidRecord))[0];

            Assert.That(record.Sequence, Is.EqualTo(1));
            Assert.That(record.Step, Is.EqualTo(5));
            Assert.That(record.Actor.Role, Is.EqualTo(ActorRole.Trainer));
            Assert.That(record.Actor.PlayerId, Is.EqualTo("t1"));
            Assert.That(record.TypeId, Is.EqualTo("clock.pause"));
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("[1]")]
        public void TryRead_NotAJournal_Fails(string json)
        {
            Assert.That(ReadError(json), Is.Not.Empty);
        }

        [TestCase("{\"commands\": []}")]
        [TestCase("{\"schemaVersion\": 2, \"commands\": []}")]
        [TestCase("{\"schemaVersion\": \"1\", \"commands\": []}")]
        public void TryRead_MissingOrUnsupportedSchemaVersion_Fails(string json)
        {
            Assert.That(ReadError(json), Does.Contain("schemaVersion"));
        }

        [Test]
        public void TryRead_CommandsNotAList_Fails()
        {
            Assert.That(ReadError("{\"schemaVersion\": 1, \"commands\": {}}"), Does.Contain("commands"));
        }

        [Test]
        public void TryRead_UnknownKey_FailsNamingTheKeyAndTheIndex()
        {
            string error = ReadError(Wrap(ValidRecord.Replace("\"step\"", "\"stepp\"")));

            Assert.That(error, Does.Contain("commands[0]"));
            Assert.That(error, Does.Contain("stepp"));
        }

        [TestCase("\"sequence\": 1, ", "sequence")]
        [TestCase("\"step\": 5, ", "step")]
        [TestCase("\"role\": \"Trainer\", ", "role")]
        [TestCase("\"type\": \"clock.pause\", ", "type")]
        [TestCase("\"durationGameSeconds\": 0, ", "durationGameSeconds")]
        public void TryRead_MissingField_FailsNamingTheField(string removed, string field)
        {
            Assert.That(ReadError(Wrap(ValidRecord.Replace(removed, string.Empty))), Does.Contain(field));
        }

        [Test]
        public void TryRead_MissingArguments_Fails()
        {
            string json = Wrap(ValidRecord.Replace(", \"arguments\": {}", string.Empty));

            Assert.That(ReadError(json), Does.Contain("arguments"));
        }

        [TestCase("\"role\": \"Trainer\"", "\"role\": \"Wizard\"")]
        [TestCase("\"role\": \"Trainer\"", "\"role\": \"trainer\"")]
        [TestCase("\"role\": \"Trainer\"", "\"role\": \"1\"")]
        [TestCase("\"step\": 5", "\"step\": -1")]
        [TestCase("\"step\": 5", "\"step\": 5.5")]
        [TestCase("\"step\": 5", "\"step\": \"5\"")]
        [TestCase("\"durationGameSeconds\": 0", "\"durationGameSeconds\": -3")]
        [TestCase("\"type\": \"clock.pause\"", "\"type\": \"\"")]
        [TestCase("\"type\": \"clock.pause\"", "\"type\": 4")]
        [TestCase("\"arguments\": {}", "\"arguments\": {\"level\": 2}")]
        [TestCase("\"arguments\": {}", "\"arguments\": []")]
        public void TryRead_BadValue_Fails(string original, string replacement)
        {
            Assert.That(ReadError(Wrap(ValidRecord.Replace(original, replacement))), Does.Contain("commands[0]"));
        }

        [Test]
        public void TryRead_CommandNotAnObject_Fails()
        {
            Assert.That(ReadError(Wrap("3")), Does.Contain("commands[0]"));
        }

        [Test]
        public void TryRead_DuplicateKey_Fails()
        {
            Assert.That(ReadError(Wrap(ValidRecord.Replace("\"step\": 5", "\"step\": 5, \"step\": 6"))), Does.Contain("invalid JSON"));
        }
    }
}
