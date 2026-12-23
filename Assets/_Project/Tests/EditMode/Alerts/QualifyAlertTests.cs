using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Simulation.Alerts;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    public sealed class QualifyAlertTests
    {
        private const int HostCount = 4;
        private const int Host = 1;

        private static readonly Actor Analyst = new Actor(ActorRole.SocAnalyst, "test");

        private EventBus _events;
        private CommandBus _commands;
        private HostTable _hosts;
        private HostAutomaton _automaton;
        private AlertDesk _desk;
        private HostSuspicion _suspicion;
        private List<AlertQualified> _qualified;

        [SetUp]
        public void SetUp()
        {
            _events = new EventBus();
            _commands = new CommandBus(() => 0);
            _hosts = new HostTable(HostCount);
            _automaton = new HostAutomaton(_hosts, _events);
            _desk = new AlertDesk(AlertSample.Catalog(), HostCount, _events);
            _suspicion = new HostSuspicion(_desk, _events, _automaton, _hosts);
            AlertCommands.Register(_commands, _desk, _suspicion);
            _qualified = new List<AlertQualified>();
            _events.Subscribe<AlertQualified>(_qualified.Add);
            _desk.Raise(AlertSample.Attack, Host, 1);
            _desk.Raise(AlertSample.Noise, Host, 2);
            _desk.Raise(AlertSample.Noise, AlertRaised.NoHost, 3);
        }

        [TearDown]
        public void TearDown()
        {
            _suspicion.Dispose();
        }

        private SubmitResult Qualify(int number, AlertVerdict verdict)
        {
            SubmitResult result = _commands.Submit(Analyst, new QualifyAlertCommand(number, verdict));
            _commands.ExecutePending();
            return result;
        }

        private void Flush()
        {
            _events.Flush(10);
        }

        [Test]
        public void Qualify_RecordsTheVerdictAndQueuesTheEvent()
        {
            int revision = _desk.Revision;

            Qualify(1, AlertVerdict.TruePositive);

            Assert.That(_desk.VerdictOf(1), Is.EqualTo(AlertVerdict.TruePositive));
            Assert.That(_desk.VerdictOf(2), Is.EqualTo(AlertVerdict.Unqualified));
            Assert.That(_desk.Revision, Is.GreaterThan(revision));
            Flush();
            Assert.That(_qualified.Count, Is.EqualTo(1));
            Assert.That(_qualified[0].AlertId, Is.EqualTo(AlertSample.Attack));
            Assert.That(_qualified[0].HostIndex, Is.EqualTo(Host));
        }

        [Test]
        public void Qualify_SameVerdictAgain_ChangesNothing()
        {
            Qualify(1, AlertVerdict.FalsePositive);
            int revision = _desk.Revision;

            Qualify(1, AlertVerdict.FalsePositive);
            Flush();

            Assert.That(_desk.Revision, Is.EqualTo(revision));
            Assert.That(_qualified.Count, Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(4)]
        public void Qualify_UnknownNumber_IsRefused(int number)
        {
            SubmitResult result = Qualify(number, AlertVerdict.TruePositive);

            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.InvalidArgument));
        }

        [Test]
        public void Command_WithoutAVerdict_CannotBeBuilt()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new QualifyAlertCommand(1, AlertVerdict.Unqualified));
        }

        [Test]
        public void Command_ReplayedFromTheJournal_GivesTheSameVerdict()
        {
            Qualify(1, AlertVerdict.TruePositive);
            Qualify(1, AlertVerdict.FalsePositive);

            Assert.That(_commands.TryCreate(_commands.Journal[1], out ICommand replayed), Is.True);
            var command = (QualifyAlertCommand)replayed;
            Assert.That(command.AlertNumber, Is.EqualTo(1));
            Assert.That(command.Verdict, Is.EqualTo(AlertVerdict.FalsePositive));
        }

        [Test]
        public void TruePositive_FlagsTheHost_UntilNoAlertOfItIsHeldTrue()
        {
            Qualify(1, AlertVerdict.TruePositive);
            Qualify(2, AlertVerdict.TruePositive);
            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Suspect));

            Qualify(1, AlertVerdict.FalsePositive);
            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Suspect));

            Qualify(2, AlertVerdict.FalsePositive);
            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void Verdicts_GivenAndTakenBackBeforeAnyStep_StayConsistent()
        {
            Qualify(1, AlertVerdict.TruePositive);
            Qualify(1, AlertVerdict.FalsePositive);
            Qualify(1, AlertVerdict.TruePositive);
            Flush();

            Qualify(1, AlertVerdict.FalsePositive);

            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void FalsePositive_NeverHealsAnInfectedHost()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);

            Qualify(1, AlertVerdict.TruePositive);
            Qualify(1, AlertVerdict.FalsePositive);

            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Infected));
        }

        [Test]
        public void FalsePositive_LeavesASuspicionItDidNotRaise()
        {
            _automaton.TryApply(Host, HostTrigger.Flag);

            Qualify(1, AlertVerdict.TruePositive);
            Qualify(1, AlertVerdict.FalsePositive);

            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Suspect));
        }

        [TestCase(AlertVerdict.TruePositive, HostState.Suspect)]
        [TestCase(AlertVerdict.FalsePositive, HostState.Healthy)]
        public void Verdict_GivenWhileIsolated_AppliesOnRelease(AlertVerdict last, HostState expected)
        {
            Qualify(1, last == AlertVerdict.TruePositive ? AlertVerdict.FalsePositive : AlertVerdict.TruePositive);
            _automaton.TryApply(Host, HostTrigger.Isolate);
            Flush();
            Qualify(1, last);
            Assert.That(_hosts.StateOf(Host), Is.EqualTo(HostState.Isolated));

            _automaton.TryApply(Host, HostTrigger.Release);
            Flush();

            Assert.That(_hosts.StateOf(Host), Is.EqualTo(expected));
        }

        [Test]
        public void Qualify_AlertWithoutHost_TouchesNoHost()
        {
            Qualify(3, AlertVerdict.TruePositive);

            for (int host = 0; host < HostCount; host++)
            {
                Assert.That(_hosts.StateOf(host), Is.EqualTo(HostState.Healthy));
            }
        }
    }
}
