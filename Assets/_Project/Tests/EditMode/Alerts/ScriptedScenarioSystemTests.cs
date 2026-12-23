using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;
using Cybertrap.Core.Randomness;
using Cybertrap.Simulation.Alerts;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    public sealed class ScriptedScenarioSystemTests
    {
        private const ulong Seed = 20261222;
        private const int StepsPerGameSecond = 2;

        private EventBus _events;
        private HostTable _hosts;
        private AlertDesk _desk;
        private ScriptedScenarioSystem _system;

        [SetUp]
        public void SetUp()
        {
            _events = new EventBus();
            _hosts = new HostTable(4);
            _desk = new AlertDesk(AlertSample.Catalog(), 4, _events);
            var script = new AlertScript(
                new[]
                {
                    new ScriptedCue(1, 0, AlertSample.Noise, ScriptedHostAction.None),
                    new ScriptedCue(3, 1, null, ScriptedHostAction.Infect),
                    new ScriptedCue(3, 1, AlertSample.Attack, ScriptedHostAction.Encrypt),
                },
                new Dictionary<HostState, string>());
            _system = new ScriptedScenarioSystem(
                script, StepsPerGameSecond, _desk, new HostAutomaton(_hosts, _events));
        }

        private void RunTo(long lastStep, long firstStep = 1)
        {
            var random = new SimRandom(Seed);
            for (long step = firstStep; step <= lastStep; step++)
            {
                _system.Step(new StepContext(step, random, _events, null));
                _events.Flush(step);
            }
        }

        [Test]
        public void Step_BeforeItsTime_PlaysNothing()
        {
            RunTo(1);

            Assert.That(_desk.Count, Is.EqualTo(0));
        }

        [Test]
        public void Step_AtItsTime_PlaysEachCueOnce()
        {
            RunTo(10);

            Assert.That(_desk.Count, Is.EqualTo(2));
            Assert.That(_desk.At(0).Step, Is.EqualTo(StepsPerGameSecond));
            Assert.That(_desk.At(1).Step, Is.EqualTo(3 * StepsPerGameSecond));
            Assert.That(_hosts.StateOf(1), Is.EqualTo(HostState.Encrypted));
        }
    }
}
