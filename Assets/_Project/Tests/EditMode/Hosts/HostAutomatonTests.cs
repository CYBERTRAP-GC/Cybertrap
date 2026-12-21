using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Core.Randomness;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Hosts
{
    /// <summary>Where a seed is used (the replay test), the generator is the seeded <see cref="SimRandom"/>, never an unseeded one.</summary>
    public sealed class HostAutomatonTests
    {
        private const int HostCount = 12;
        private const int Host = 3;
        private const ulong ReplaySeed = 20261221;
        private const int ReplayTriggers = 500;

        private EventBus _bus;
        private HostTable _table;
        private HostAutomaton _automaton;
        private List<HostStateChanged> _changes;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _table = new HostTable(HostCount);
            _automaton = new HostAutomaton(_table, _bus);
            _changes = new List<HostStateChanged>();
            _bus.Subscribe<HostStateChanged>(e => _changes.Add(e));
        }

        [Test]
        public void NewTable_StartsWithEveryHostHealthy()
        {
            Assert.That(_table.Count, Is.EqualTo(HostCount));
            for (int i = 0; i < HostCount; i++)
            {
                Assert.That(_table.StateOf(i), Is.EqualTo(HostState.Healthy));
            }
        }

        [Test]
        public void TryApply_AcceptedTrigger_ChangesTheStateAndQueuesTheEvent()
        {
            bool changed = _automaton.TryApply(Host, HostTrigger.Infect);
            _bus.Flush(1);

            Assert.That(changed, Is.True);
            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Infected));
            Assert.That(_changes, Has.Count.EqualTo(1));
            Assert.That(_changes[0].HostIndex, Is.EqualTo(Host));
            Assert.That(_changes[0].Previous, Is.EqualTo(HostState.Healthy));
            Assert.That(_changes[0].Current, Is.EqualTo(HostState.Infected));
        }

        [Test]
        public void TryApply_AcceptedTrigger_DoesNotDeliverBeforeTheFlush()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);

            Assert.That(_changes, Is.Empty);
            Assert.That(_bus.PendingCount, Is.EqualTo(1));
        }

        [Test]
        public void TryApply_RefusedTrigger_ChangesNothingAndPublishesNothing()
        {
            bool changed = _automaton.TryApply(Host, HostTrigger.Encrypt);
            _bus.Flush(1);

            Assert.That(changed, Is.False);
            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Healthy));
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void TryApply_OnlyTouchesTheHostItIsGiven()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);

            for (int i = 0; i < HostCount; i++)
            {
                Assert.That(_table.StateOf(i), Is.EqualTo(i == Host ? HostState.Infected : HostState.Healthy), $"host {i}");
            }
        }

        [Test]
        public void TryApply_InfectionRunsToEncryption()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);
            _automaton.TryApply(Host, HostTrigger.Encrypt);
            _bus.Flush(1);

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Encrypted));
            Assert.That(_changes, Has.Count.EqualTo(2));
            Assert.That(_changes[1].Previous, Is.EqualTo(HostState.Infected));
            Assert.That(_changes[1].Current, Is.EqualTo(HostState.Encrypted));
        }

        [Test]
        public void TryApply_SuspectHost_CanBeClearedOrCleaned()
        {
            _automaton.TryApply(Host, HostTrigger.Flag);
            Assert.That(_automaton.TryApply(Host, HostTrigger.Clear), Is.True);
            _automaton.TryApply(Host, HostTrigger.Flag);
            Assert.That(_automaton.TryApply(Host, HostTrigger.Clean), Is.True);

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void TryApply_IsolateThenRelease_AnInfectedHostStaysInfected()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);
            _automaton.TryApply(Host, HostTrigger.Isolate);
            _bus.Flush(1);

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Isolated));

            _automaton.TryApply(Host, HostTrigger.Release);
            _bus.Flush(2);

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Infected));
            Assert.That(_changes[1].Previous, Is.EqualTo(HostState.Infected));
            Assert.That(_changes[1].Current, Is.EqualTo(HostState.Isolated));
            Assert.That(_changes[2].Previous, Is.EqualTo(HostState.Isolated));
            Assert.That(_changes[2].Current, Is.EqualTo(HostState.Infected));
        }

        [Test]
        public void TryApply_IsolateThenRelease_RestoresEachStateItHad()
        {
            foreach (HostTrigger[] path in new[]
            {
                new HostTrigger[0],
                new[] { HostTrigger.Flag },
                new[] { HostTrigger.Infect },
                new[] { HostTrigger.Infect, HostTrigger.Encrypt },
            })
            {
                var table = new HostTable(1);
                var automaton = new HostAutomaton(table, new EventBus());
                foreach (HostTrigger trigger in path)
                {
                    automaton.TryApply(0, trigger);
                }

                HostState before = table.StateOf(0);

                automaton.TryApply(0, HostTrigger.Isolate);
                automaton.TryApply(0, HostTrigger.Release);

                Assert.That(table.StateOf(0), Is.EqualTo(before), $"after {path.Length} triggers");
            }
        }

        [Test]
        public void TryApply_IsolatedHost_AcceptsNothingExceptRelease()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);
            _automaton.TryApply(Host, HostTrigger.Isolate);

            foreach (HostTrigger trigger in new[]
            {
                HostTrigger.Flag, HostTrigger.Clear, HostTrigger.Infect, HostTrigger.Encrypt, HostTrigger.Isolate, HostTrigger.Clean
            })
            {
                Assert.That(_automaton.TryApply(Host, trigger), Is.False, trigger.ToString());
            }

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Isolated));
        }

        [Test]
        public void TryApply_ReleasedHost_ForgetsTheOldIsolation()
        {
            _automaton.TryApply(Host, HostTrigger.Infect);
            _automaton.TryApply(Host, HostTrigger.Isolate);
            _automaton.TryApply(Host, HostTrigger.Release);
            _automaton.TryApply(Host, HostTrigger.Clean);
            _automaton.TryApply(Host, HostTrigger.Isolate);
            _automaton.TryApply(Host, HostTrigger.Release);

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void TryApply_UnknownHost_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _automaton.TryApply(-1, HostTrigger.Infect));
            Assert.Throws<ArgumentOutOfRangeException>(() => _automaton.TryApply(HostCount, HostTrigger.Infect));
        }

        [Test]
        public void TryApply_UnknownTrigger_ThrowsAndChangesNothing()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _automaton.TryApply(Host, (HostTrigger)99));

            Assert.That(_table.StateOf(Host), Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void StateOf_UnknownHost_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _table.StateOf(HostCount));
        }

        [Test]
        public void Constructors_RejectNullsAndNegativeCounts()
        {
            Assert.Throws<ArgumentNullException>(() => new HostAutomaton(null, _bus));
            Assert.Throws<ArgumentNullException>(() => new HostAutomaton(_table, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HostTable(-1));
        }

        [Test]
        public void ATableWithNoHost_IsValid()
        {
            var table = new HostTable(0);

            Assert.That(table.Count, Is.EqualTo(0));
        }

        [Test]
        public void SameSeed_GivesTheSameStatesAndTheSameEvents()
        {
            (HostState[] states, List<string> events) first = Replay(ReplaySeed);
            (HostState[] states, List<string> events) second = Replay(ReplaySeed);

            Assert.That(second.states, Is.EqualTo(first.states));
            Assert.That(second.events, Is.EqualTo(first.events));
            Assert.That(first.events, Is.Not.Empty);
        }

        [Test]
        public void DifferentSeeds_GiveDifferentRuns()
        {
            (HostState[] states, List<string> events) first = Replay(ReplaySeed);
            (HostState[] states, List<string> events) other = Replay(ReplaySeed + 1);

            Assert.That(other.events, Is.Not.EqualTo(first.events));
        }

        [Test]
        public void ARandomRun_NeverBreaksTheRules()
        {
            var random = new SimRandom(ReplaySeed);
            var triggers = (HostTrigger[])Enum.GetValues(typeof(HostTrigger));
            for (int i = 0; i < ReplayTriggers; i++)
            {
                int host = random.NextInt(HostCount);
                HostState previous = _table.StateOf(host);
                HostTrigger trigger = triggers[random.NextInt(triggers.Length)];

                bool changed = _automaton.TryApply(host, trigger);

                bool expected = HostTransitions.TryResolve(previous, trigger, HostState.Healthy, out _);
                Assert.That(changed, Is.EqualTo(expected), $"step {i}: {previous} + {trigger}");
                if (!changed)
                {
                    Assert.That(_table.StateOf(host), Is.EqualTo(previous), $"step {i}");
                }
            }
        }

        private static (HostState[] States, List<string> Events) Replay(ulong seed)
        {
            var bus = new EventBus();
            var table = new HostTable(HostCount);
            var automaton = new HostAutomaton(table, bus);
            var events = new List<string>();
            bus.Subscribe<HostStateChanged>(e => events.Add($"{e.HostIndex}:{e.Previous}>{e.Current}"));
            var random = new SimRandom(seed);
            var triggers = (HostTrigger[])Enum.GetValues(typeof(HostTrigger));
            for (int i = 0; i < ReplayTriggers; i++)
            {
                automaton.TryApply(random.NextInt(HostCount), triggers[random.NextInt(triggers.Length)]);
                bus.Flush(i + 1);
            }

            var states = new HostState[HostCount];
            for (int i = 0; i < HostCount; i++)
            {
                states[i] = table.StateOf(i);
            }

            return (states, events);
        }
    }
}
