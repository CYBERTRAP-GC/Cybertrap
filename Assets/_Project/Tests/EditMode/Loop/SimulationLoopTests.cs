using System;
using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Randomness;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Loop
{
    /// <summary>Frame times are powers of two so the clock arithmetic is exact. The loop itself has no randomness.</summary>
    public sealed class SimulationLoopTests
    {
        // 1 step per game second, base tempo 4, levels x1 x2: 4 steps per real second, so 0.25 s is one step.
        private const double OneStep = 0.25;
        private const int StepCap = 8;

        private sealed class LogSystem : ISimulationSystem
        {
            private readonly string _name;
            private readonly List<string> _log;

            public LogSystem(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public void Step(in StepContext context)
            {
                _log.Add($"{context.Step}:{_name}");
            }
        }

        private sealed class ActionSystem : ISimulationSystem
        {
            private readonly Action<StepContext> _action;

            public ActionSystem(Action<StepContext> action)
            {
                _action = action;
            }

            public void Step(in StepContext context)
            {
                _action(context);
            }
        }

        private readonly struct Tick : IGameEvent
        {
            public Tick(long step)
            {
                Step = step;
            }

            public long Step { get; }
        }

        private sealed class NoteCommand : ICommand
        {
            public string TypeId => "test.note";

            public int DurationGameSeconds => 0;

            public void WriteArguments(CommandArguments arguments)
            {
            }
        }

        private GameClock _clock;
        private CommandBus _commands;
        private EventBus _events;
        private SimRandom _random;
        private SimulationLoop _loop;
        private List<string> _log;
        private int _notesRun;

        [SetUp]
        public void SetUp()
        {
            _clock = new GameClock(new ClockSettings(1, 4, new[] { 1.0, 2.0 }, 0, StepCap));
            _commands = new CommandBus(() => _clock.StepCount);
            ClockCommands.Register(_commands, _clock, restrictPauseToTrainer: false);
            _notesRun = 0;
            _commands.Register("test.note", arguments => new NoteCommand(), command => _notesRun++);
            _events = new EventBus();
            _random = new SimRandom(1);
            _loop = new SimulationLoop(_clock, _commands, _events, _random);
            _log = new List<string>();
        }

        private static readonly Actor Player = new Actor(ActorRole.SystemsAdmin, "p1");

        [Test]
        public void PhaseOrder_IsTheOneOfTheArchitecturePage()
        {
            Assert.That(SimulationLoop.PhaseOrder, Is.EqualTo(new[]
            {
                SimulationPhase.ActionQueue,
                SimulationPhase.Attacker,
                SimulationPhase.Propagation,
                SimulationPhase.ScenarioTriggers,
                SimulationPhase.Economy,
            }));
        }

        [Test]
        public void RunFrame_SystemsAddedInAnyOrder_RunPhaseByPhase()
        {
            _loop.AddSystem(SimulationPhase.Economy, new LogSystem("economy", _log));
            _loop.AddSystem(SimulationPhase.ActionQueue, new LogSystem("actions", _log));
            _loop.AddSystem(SimulationPhase.ScenarioTriggers, new LogSystem("triggers", _log));
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("propagation", _log));
            _loop.AddSystem(SimulationPhase.Attacker, new LogSystem("attacker", _log));

            _loop.RunFrame(OneStep);

            Assert.That(_log, Is.EqualTo(new[] { "1:actions", "1:attacker", "1:propagation", "1:triggers", "1:economy" }));
        }

        [Test]
        public void RunFrame_SystemsOfTheSamePhase_RunInTheOrderTheyWereAdded()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("b", _log));
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("a", _log));
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("c", _log));

            _loop.RunFrame(OneStep);

            Assert.That(_log, Is.EqualTo(new[] { "1:b", "1:a", "1:c" }));
        }

        [Test]
        public void RunFrame_ReturnsTheStepsRunAndStepNumbersContinueAcrossFrames()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("p", _log));

            int first = _loop.RunFrame(OneStep * 2);
            int second = _loop.RunFrame(OneStep * 3);

            Assert.That(first, Is.EqualTo(2));
            Assert.That(second, Is.EqualTo(3));
            Assert.That(_log, Is.EqualTo(new[] { "1:p", "2:p", "3:p", "4:p", "5:p" }));
            Assert.That(_clock.StepCount, Is.EqualTo(5));
        }

        [Test]
        public void RunFrame_LessThanAStep_RunsNothing()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("p", _log));

            Assert.That(_loop.RunFrame(OneStep / 2), Is.EqualTo(0));
            Assert.That(_log, Is.Empty);
        }

        [Test]
        public void RunFrame_LongFrame_RunsAtMostTheStepCap()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("p", _log));

            int steps = _loop.RunFrame(1000);

            Assert.That(steps, Is.EqualTo(StepCap));
            Assert.That(_log, Has.Count.EqualTo(StepCap));
        }

        [Test]
        public void RunFrame_EventsPublishedInAStep_AreDeliveredOnceAfterEverySystemHasRun()
        {
            _loop.AddSystem(SimulationPhase.ActionQueue, new ActionSystem(c => c.Events.Publish(new Tick(c.Step))));
            _loop.AddSystem(SimulationPhase.Economy, new LogSystem("economy", _log));
            _events.Subscribe<Tick>(e => _log.Add($"{e.Step}:event@{_events.CurrentStep}"));

            _loop.RunFrame(OneStep);

            Assert.That(_log, Is.EqualTo(new[] { "1:economy", "1:event@1" }));
        }

        [Test]
        public void RunFrame_SeveralStepsInAFrame_EachStepDeliversItsOwnEventsBeforeTheNextStepStarts()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new ActionSystem(c => c.Events.Publish(new Tick(c.Step))));
            _loop.AddSystem(SimulationPhase.Economy, new LogSystem("economy", _log));
            _events.Subscribe<Tick>(e => _log.Add($"{e.Step}:event"));

            _loop.RunFrame(OneStep * 2);

            Assert.That(_log, Is.EqualTo(new[] { "1:economy", "1:event", "2:economy", "2:event" }));
        }

        [Test]
        public void RunFrame_EventPublishedByAListener_IsDeliveredInTheSameStep()
        {
            _loop.AddSystem(SimulationPhase.ActionQueue, new ActionSystem(c =>
            {
                if (c.Step == 1)
                {
                    c.Events.Publish(new Tick(1));
                }
            }));
            _events.Subscribe<Tick>(e =>
            {
                _log.Add($"tick{e.Step}@{_events.CurrentStep}");
                if (e.Step == 1)
                {
                    _events.Publish(new Tick(99));
                }
            });

            _loop.RunFrame(OneStep * 2);

            Assert.That(_log, Is.EqualTo(new[] { "tick1@1", "tick99@1" }));
        }

        [Test]
        public void RunFrame_ListenersThatKeepAnswering_Throws()
        {
            _events.Subscribe<Tick>(e => _events.Publish(new Tick(e.Step)));
            _events.Publish(new Tick(1));

            Assert.That(() => _loop.RunFrame(0), Throws.InvalidOperationException);
        }

        [Test]
        public void RunFrame_Paused_StillDeliversWhatIsWaiting()
        {
            _events.Subscribe<Tick>(e => _log.Add($"tick@{_events.CurrentStep}"));
            _loop.RunFrame(OneStep);
            _clock.Pause();
            _events.Publish(new Tick(5));

            _loop.RunFrame(OneStep);

            Assert.That(_log, Is.EqualTo(new[] { "tick@1" }));
        }

        [Test]
        public void RunFrame_CommandsRunBeforeTheStepsOfTheFrame()
        {
            _loop.AddSystem(SimulationPhase.ActionQueue, new ActionSystem(c => _log.Add($"step{c.Step}:notes={_notesRun}")));
            _commands.Submit(Player, new NoteCommand());

            _loop.RunFrame(OneStep);

            Assert.That(_log, Is.EqualTo(new[] { "step1:notes=1" }));
        }

        [Test]
        public void RunFrame_JournalDatesCommandsWithTheStepsAlreadyRun()
        {
            _loop.RunFrame(OneStep * 3);
            _commands.Submit(Player, new NoteCommand());

            _loop.RunFrame(OneStep);

            Assert.That(_commands.Journal[0].Step, Is.EqualTo(3));
        }

        [Test]
        public void RunFrame_CommandSubmittedByASystem_RunsAtTheStartOfTheNextFrameAsTheSystem()
        {
            _loop.AddSystem(SimulationPhase.ScenarioTriggers, new ActionSystem(c =>
            {
                if (c.Step == 1)
                {
                    c.Commands.Submit(Actor.System, new NoteCommand());
                }
            }));
            _loop.AddSystem(SimulationPhase.ActionQueue, new ActionSystem(c => _log.Add($"{c.Step}:notes={_notesRun}")));

            _loop.RunFrame(OneStep * 2);

            Assert.That(_log, Is.EqualTo(new[] { "1:notes=0", "2:notes=0" }), "not inside the frame that submitted it");

            _loop.RunFrame(OneStep);

            Assert.That(_log[2], Is.EqualTo("3:notes=1"));
            Assert.That(_commands.Journal[0].Actor.Role, Is.EqualTo(ActorRole.System));
            Assert.That(_commands.Journal[0].Step, Is.EqualTo(2));
        }

        [Test]
        public void RunFrame_Paused_RunsNoStepButStillRunsCommands()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("p", _log));
            _commands.Submit(Player, new PauseClockCommand());
            _loop.RunFrame(0);

            int steps = _loop.RunFrame(10);

            Assert.That(steps, Is.EqualTo(0));
            Assert.That(_log, Is.Empty);
            Assert.That(_clock.IsPaused, Is.True);
        }

        [Test]
        public void RunFrame_ResumeSubmittedWhilePaused_RunsTheStepsOfThatSameFrame()
        {
            _loop.AddSystem(SimulationPhase.Propagation, new LogSystem("p", _log));
            _commands.Submit(Player, new PauseClockCommand());
            _loop.RunFrame(0);

            _commands.Submit(Player, new ResumeClockCommand());
            int steps = _loop.RunFrame(OneStep);

            Assert.That(steps, Is.EqualTo(1));
            Assert.That(_log, Is.EqualTo(new[] { "1:p" }));
        }

        [Test]
        public void RunFrame_SpeedChangeCommand_ChangesHowManyStepsTheFrameRuns()
        {
            _commands.Submit(Player, new SetClockSpeedCommand(1));

            int steps = _loop.RunFrame(OneStep);

            Assert.That(steps, Is.EqualTo(2));
        }

        [Test]
        public void RunFrame_SystemDrawsFromTheLoopRandom()
        {
            int drawn = -1;
            _loop.AddSystem(SimulationPhase.Attacker, new ActionSystem(c => drawn = c.Random.NextInt(1000)));
            var expected = new SimRandom(1).NextInt(1000);

            _loop.RunFrame(OneStep);

            Assert.That(drawn, Is.EqualTo(expected));
        }

        [Test]
        public void AddSystem_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _loop.AddSystem(SimulationPhase.Economy, null));
        }

        [Test]
        public void AddSystem_UnknownPhase_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _loop.AddSystem((SimulationPhase)99, new LogSystem("x", _log)));
        }

        [Test]
        public void AddSystem_WhileRunning_Throws()
        {
            _loop.AddSystem(SimulationPhase.Economy, new ActionSystem(c => _loop.AddSystem(SimulationPhase.Economy, new LogSystem("late", _log))));

            Assert.Throws<InvalidOperationException>(() => _loop.RunFrame(OneStep));
        }

        [Test]
        public void RunFrame_CalledByASystem_Throws()
        {
            _loop.AddSystem(SimulationPhase.Economy, new ActionSystem(c => _loop.RunFrame(OneStep)));

            Assert.Throws<InvalidOperationException>(() => _loop.RunFrame(OneStep));
        }

        [Test]
        public void RunFrame_AfterASystemThrew_TheLoopCanRunAgain()
        {
            bool fail = true;
            _loop.AddSystem(SimulationPhase.Economy, new ActionSystem(c =>
            {
                if (fail)
                {
                    throw new InvalidOperationException("boom");
                }
            }));
            Assert.Throws<InvalidOperationException>(() => _loop.RunFrame(OneStep));

            fail = false;

            Assert.DoesNotThrow(() => _loop.RunFrame(OneStep));
        }

        [Test]
        public void Constructor_NullPart_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new SimulationLoop(null, _commands, _events, _random));
            Assert.Throws<ArgumentNullException>(() => new SimulationLoop(_clock, null, _events, _random));
            Assert.Throws<ArgumentNullException>(() => new SimulationLoop(_clock, _commands, null, _random));
            Assert.Throws<ArgumentNullException>(() => new SimulationLoop(_clock, _commands, _events, null));
        }
    }
}
