using System;
using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Randomness;
using Cybertrap.Core.State;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.State
{
    public sealed class GameStateTests
    {
        private const ulong Seed = 20270104;

        private sealed class Counter
        {
            public int Value { get; set; }
        }

        private GameClock _clock;
        private SimRandom _random;
        private CommandBus _commands;
        private EventBus _events;
        private GameState _state;
        private int _counter;

        [SetUp]
        public void SetUp()
        {
            _clock = new GameClock(new ClockSettings(1, 1, new[] { 1.0 }, 0, 100));
            _random = new SimRandom(Seed);
            _commands = new CommandBus(() => _clock.StepCount);
            ClockCommands.Register(_commands, _clock, restrictPauseToTrainer: false);
            _events = new EventBus();
            _state = new GameState(_clock, _random, _commands, _events);
            _state.Add(StatePart.Of("counter", () => new Counter { Value = _counter }, saved => _counter = saved.Value));
        }

        [Test]
        public void Restore_ASnapshot_PutsEverythingBack()
        {
            _counter = 3;
            _clock.Advance(5);
            _random.NextUInt64();
            GameSnapshot snapshot = _state.Capture();
            ulong randomState = _random.State;

            _counter = 9;
            _clock.Advance(5);
            _random.NextUInt64();
            _state.Restore(snapshot);

            Assert.That(_counter, Is.EqualTo(3));
            Assert.That(_clock.StepCount, Is.EqualTo(5));
            Assert.That(_random.State, Is.EqualTo(randomState));
            Assert.That(snapshot.Seed, Is.EqualTo(Seed));
        }

        [Test]
        public void Restore_DropsWhatWasWaiting()
        {
            GameSnapshot snapshot = _state.Capture();
            _commands.Submit(Actor.System, new PauseClockCommand());
            _events.Publish(new AlertRaised(1, "a", AlertRaised.NoHost));

            _state.Restore(snapshot);

            Assert.That(_commands.PendingCount, Is.Zero);
            Assert.That(_events.PendingCount, Is.Zero);
        }

        [Test]
        public void Capture_WithACommandWaiting_Throws()
        {
            _commands.Submit(Actor.System, new PauseClockCommand());

            Assert.That(() => _state.Capture(), Throws.InvalidOperationException);
        }

        [Test]
        public void Restore_WithoutAPartOfThisGame_Throws()
        {
            GameSnapshot snapshot = _state.Capture();
            var other = new GameSnapshot(
                snapshot.Seed, snapshot.Clock, snapshot.RandomState, snapshot.NextSequence, snapshot.Journal,
                new List<PartSnapshot>());

            Assert.That(() => _state.Restore(other), Throws.ArgumentException);
        }

        [Test]
        public void Add_APartTwice_Throws()
        {
            StatePart again = StatePart.Of<Counter>("counter", () => null, saved => { });

            Assert.That(() => _state.Add(again), Throws.TypeOf<ArgumentException>());
        }
    }
}
