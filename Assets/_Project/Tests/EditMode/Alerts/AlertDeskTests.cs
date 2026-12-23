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

        [Test]
        public void HostStateAlerts_NamedState_RaisesItsAlertAtTheStepOfTheChange()
        {
            var automaton = new HostAutomaton(new HostTable(HostCount), _events);
            var byState = new Dictionary<HostState, string> { { HostState.Infected, AlertSample.Attack } };
            using var alerts = new HostStateAlerts(_events, byState, _desk);

            automaton.TryApply(2, HostTrigger.Infect);
            _events.Flush(7);

            Assert.That(_desk.Count, Is.EqualTo(1));
            Assert.That(_desk.At(0).HostIndex, Is.EqualTo(2));
            Assert.That(_desk.At(0).Step, Is.EqualTo(7));
        }

        [Test]
        public void HostStateAlerts_ReleaseFromIsolationOrDisposed_RaisesNothing()
        {
            var automaton = new HostAutomaton(new HostTable(HostCount), _events);
            var byState = new Dictionary<HostState, string> { { HostState.Infected, AlertSample.Attack } };
            var alerts = new HostStateAlerts(_events, byState, _desk);
            automaton.TryApply(2, HostTrigger.Infect);
            automaton.TryApply(2, HostTrigger.Isolate);
            automaton.TryApply(2, HostTrigger.Release);
            _events.Flush(1);
            alerts.Dispose();
            automaton.TryApply(3, HostTrigger.Infect);
            _events.Flush(2);

            Assert.That(_desk.Count, Is.EqualTo(1));
        }
    }
}
