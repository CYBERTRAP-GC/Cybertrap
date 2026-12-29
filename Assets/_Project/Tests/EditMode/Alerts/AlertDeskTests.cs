using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Simulation.Alerts;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    public sealed class AlertDeskTests
    {
        private const int HostCount = 4;

        private EventBus _events;
        private AlertDesk _desk;
        private List<AlertRaised> _raised;

        [SetUp]
        public void SetUp()
        {
            _events = new EventBus();
            _desk = new AlertDesk(AlertSample.Catalog(), HostCount, _events);
            _raised = new List<AlertRaised>();
            _events.Subscribe<AlertRaised>(_raised.Add);
        }

        [Test]
        public void Raise_RecordsTheAlertAndQueuesTheEvent()
        {
            _desk.Raise(AlertSample.Noise, 1, 5);
            int number = _desk.Raise(AlertSample.Noise, 1, 9);

            Assert.That(number, Is.EqualTo(2));
            Assert.That(_desk.Count, Is.EqualTo(2));
            Assert.That(_desk.At(1).Step, Is.EqualTo(9));
            Assert.That(_raised, Is.Empty, "events wait for the flush");
            _events.Flush(9);
            Assert.That(_raised[1].Number, Is.EqualTo(2));
            Assert.That(_raised[1].HostIndex, Is.EqualTo(1));
        }

        [Test]
        public void Raise_UnknownAlertOrHost_Throws()
        {
            Assert.Throws<ArgumentException>(() => _desk.Raise("nope", 0, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => _desk.Raise(AlertSample.Noise, HostCount, 1));
            Assert.That(_desk.Count, Is.EqualTo(0));
        }

        // Two VLANs of two hosts.
        private static List<Host> Hosts()
        {
            var hosts = new List<Host>();
            for (int i = 0; i < HostCount; i++)
            {
                hosts.Add(new Host(
                    i, "host-" + i, 0, i / 2, 0, HostRole.Workstation, Array.Empty<int>(), false, false));
            }

            return hosts;
        }

        private HostStateAlerts StateAlerts(HostState state, int maxPerVlan = HostCount)
        {
            var byState = new Dictionary<HostState, string> { { state, AlertSample.Attack } };
            return new HostStateAlerts(_events, byState, _desk, Hosts(), maxPerVlan);
        }

        [Test]
        public void HostStateAlerts_NamedState_RaisesItsAlertAtTheStepOfTheChange()
        {
            var automaton = new HostAutomaton(new HostTable(HostCount), _events);
            using HostStateAlerts alerts = StateAlerts(HostState.Encrypted);

            automaton.TryApply(2, HostTrigger.Infect);
            automaton.TryApply(2, HostTrigger.Encrypt);
            _events.FlushUntilEmpty(7);

            Assert.That(_desk.Count, Is.EqualTo(1));
            Assert.That(_desk.At(0).HostIndex, Is.EqualTo(2));
            Assert.That(_desk.At(0).Step, Is.EqualTo(7));
        }

        [Test]
        public void HostStateAlerts_Infection_IsToldOnlyOnceDetected()
        {
            var automaton = new HostAutomaton(new HostTable(HostCount), _events);
            using HostStateAlerts alerts = StateAlerts(HostState.Infected);
            automaton.TryApply(2, HostTrigger.Infect);
            _events.FlushUntilEmpty(1);
            Assert.That(_desk.Count, Is.Zero);

            _events.Publish(new InfectionDetected(2));
            _events.FlushUntilEmpty(2);

            Assert.That(_desk.Count, Is.EqualTo(1));
            Assert.That(_desk.At(0).HostIndex, Is.EqualTo(2));
        }

        [Test]
        public void HostStateAlerts_SameVlan_StopsAtTheCap()
        {
            using HostStateAlerts alerts = StateAlerts(HostState.Infected, maxPerVlan: 1);

            for (int host = 0; host < HostCount; host++)
            {
                _events.Publish(new InfectionDetected(host));
            }

            _events.FlushUntilEmpty(1);

            Assert.That(_desk.Count, Is.EqualTo(2));
            Assert.That(_desk.At(0).HostIndex, Is.EqualTo(0));
            Assert.That(_desk.At(1).HostIndex, Is.EqualTo(2));
        }

        [Test]
        public void HostStateAlerts_ReleaseFromIsolationOrDisposed_RaisesNothing()
        {
            var automaton = new HostAutomaton(new HostTable(HostCount), _events);
            HostStateAlerts alerts = StateAlerts(HostState.Encrypted);
            automaton.TryApply(2, HostTrigger.Infect);
            automaton.TryApply(2, HostTrigger.Encrypt);
            automaton.TryApply(2, HostTrigger.Isolate);
            automaton.TryApply(2, HostTrigger.Release);
            _events.FlushUntilEmpty(1);
            alerts.Dispose();
            automaton.TryApply(3, HostTrigger.Infect);
            automaton.TryApply(3, HostTrigger.Encrypt);
            _events.Publish(new InfectionDetected(3));
            _events.FlushUntilEmpty(2);

            Assert.That(_desk.Count, Is.EqualTo(1));
        }
    }
}
