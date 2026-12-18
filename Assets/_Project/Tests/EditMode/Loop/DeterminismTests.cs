using System;
using System.Collections.Generic;
using System.Linq;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;
using Cybertrap.Core.Randomness;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Loop
{
    /// <summary>
    /// The promise of the architecture page: same seed and same commands, same game. A toy outbreak
    /// (a ring of hosts, a spread system that draws from the seeded generator, an isolate command)
    /// is run several ways and must always end the same.
    /// </summary>
    public sealed class DeterminismTests
    {
        private const ulong Seed = 20261218;
        private const int HostCount = 12;
        private const double SpreadProbability = 0.3;
        private const string IsolateId = "test.isolate";

        // 1 step per game second, base tempo 8, one level: 8 steps per real second, 0.125 s per step.
        private const double StepSeconds = 0.125;
        private const int StepsPerFrame = 2;
        private const int Frames = 40;

        private sealed class IsolateCommand : ICommand
        {
            public IsolateCommand(int host)
            {
                Host = host;
            }

            public int Host { get; }

            public string TypeId => IsolateId;

            public int DurationGameSeconds => 0;

            public static IsolateCommand From(CommandArguments arguments)
            {
                return new IsolateCommand(arguments.GetInt("host"));
            }

            public void WriteArguments(CommandArguments arguments)
            {
                arguments.Add("host", Host);
            }
        }

        private sealed class OutbreakWorld
        {
            public readonly HostState[] States = new HostState[HostCount];
            public readonly List<string> EventLog = new List<string>();
        }

        private sealed class SpreadSystem : ISimulationSystem
        {
            private readonly OutbreakWorld _world;

            public SpreadSystem(OutbreakWorld world)
            {
                _world = world;
            }

            public void Step(in StepContext context)
            {
                // Read the states first, then change them: the result must not depend on the order of the loop.
                var infectedNow = new List<int>();
                for (int i = 0; i < HostCount; i++)
                {
                    if (_world.States[i] == HostState.Infected)
                    {
                        infectedNow.Add(i);
                    }
                }

                foreach (int source in infectedNow)
                {
                    int target = (source + 1 + context.Random.NextInt(2)) % HostCount;
                    if (context.Random.Chance(SpreadProbability) && _world.States[target] == HostState.Healthy)
                    {
                        _world.States[target] = HostState.Infected;
                        context.Events.Publish(new HostStateChanged(target, HostState.Healthy, HostState.Infected));
                    }
                }
            }
        }

        private sealed class Game
        {
            public Game(ulong seed)
            {
                World = new OutbreakWorld();
                Clock = new GameClock(new ClockSettings(1, 8, new[] { 1.0 }, 0, 100));
                Events = new EventBus();
                Commands = new CommandBus(() => Clock.StepCount);
                Random = new SimRandom(seed);
                Loop = new SimulationLoop(Clock, Commands, Events, Random);
                Commands.Register(IsolateId, IsolateCommand.From, command =>
                {
                    HostState previous = World.States[command.Host];
                    World.States[command.Host] = HostState.Isolated;
                    Events.Publish(new HostStateChanged(command.Host, previous, HostState.Isolated));
                });
                Loop.AddSystem(SimulationPhase.Propagation, new SpreadSystem(World));
                Events.Subscribe<HostStateChanged>(e =>
                    World.EventLog.Add($"{Events.CurrentStep}:{e.HostIndex}:{e.Previous}>{e.Current}"));
                World.States[0] = HostState.Infected;
            }

            public OutbreakWorld World { get; }

            public GameClock Clock { get; }

            public EventBus Events { get; }

            public CommandBus Commands { get; }

            public SimRandom Random { get; }

            public SimulationLoop Loop { get; }

            public string Summary()
            {
                return string.Join(",", World.States) + "|" + string.Join(";", World.EventLog) + "|" + Random.State;
            }
        }

        private static readonly Actor Player = new Actor(ActorRole.NetworkAdmin, "p1");

        /// <summary>Plays the game frame by frame; the player isolates hosts 1 and 5 at chosen frames.</summary>
        private static Game PlayLive(ulong seed, int stepsPerFrame)
        {
            var game = new Game(seed);
            int totalFrames = Frames * StepsPerFrame / stepsPerFrame;
            for (int frame = 0; frame < totalFrames; frame++)
            {
                int stepsDone = frame * stepsPerFrame;
                if (stepsDone == 10)
                {
                    game.Commands.Submit(Player, new IsolateCommand(1));
                }

                if (stepsDone == 40)
                {
                    game.Commands.Submit(Player, new IsolateCommand(5));
                }

                game.Loop.RunFrame(stepsPerFrame * StepSeconds);
            }

            return game;
        }

        /// <summary>Plays the game again from a seed and a journal only, with the steps cut however the commands require.</summary>
        private static Game Replay(ulong seed, IReadOnlyList<CommandRecord> journal, long totalSteps)
        {
            var game = new Game(seed);
            foreach (CommandRecord record in journal)
            {
                RunUntilStep(game, record.Step);
                Assert.That(game.Commands.TryCreate(record, out ICommand command), Is.True);
                game.Commands.Submit(record.Actor, command);
                game.Loop.RunFrame(0);
            }

            RunUntilStep(game, totalSteps);
            return game;
        }

        private static void RunUntilStep(Game game, long step)
        {
            long missing = step - game.Clock.StepCount;
            Assert.That(missing, Is.GreaterThanOrEqualTo(0));
            if (missing > 0)
            {
                game.Loop.RunFrame(missing * StepSeconds);
            }
        }

        [Test]
        public void SameSeedAndSameCommands_GiveTheSameGame()
        {
            Game first = PlayLive(Seed, StepsPerFrame);
            Game second = PlayLive(Seed, StepsPerFrame);

            Assert.That(second.Summary(), Is.EqualTo(first.Summary()));
        }

        [Test]
        public void TheOutbreak_ActuallySpreadsAndTheIsolationsHappen()
        {
            Game game = PlayLive(Seed, StepsPerFrame);

            int infected = game.World.States.Count(s => s == HostState.Infected);
            Assert.That(infected, Is.GreaterThan(1), "the toy outbreak must spread for the comparison to mean something");
            Assert.That(game.World.States[1], Is.EqualTo(HostState.Isolated));
            Assert.That(game.World.States[5], Is.EqualTo(HostState.Isolated));
            Assert.That(game.Commands.Journal, Has.Count.EqualTo(2));
        }

        [Test]
        public void DifferentSeeds_GiveDifferentGames()
        {
            var summaries = new HashSet<string>();
            for (ulong seed = Seed; seed < Seed + 5; seed++)
            {
                summaries.Add(PlayLive(seed, StepsPerFrame).Summary());
            }

            Assert.That(summaries.Count, Is.GreaterThan(1));
        }

        [Test]
        public void ReplayFromSeedAndJournal_GivesTheSameGame()
        {
            Game live = PlayLive(Seed, StepsPerFrame);

            Game replayed = Replay(Seed, live.Commands.Journal, live.Clock.StepCount);

            Assert.That(replayed.Summary(), Is.EqualTo(live.Summary()));
        }

        [Test]
        public void ReplayFromTheJournalAfterAJsonRoundTrip_GivesTheSameGame()
        {
            Game live = PlayLive(Seed, StepsPerFrame);
            string json = Cybertrap.Content.Commands.CommandJournalJson.Write(live.Commands.Journal);
            bool ok = Cybertrap.Content.Commands.CommandJournalJson.TryRead(json, out List<CommandRecord> records, out string error);
            Assert.That(ok, Is.True, error);

            Game replayed = Replay(Seed, records, live.Clock.StepCount);

            Assert.That(replayed.Summary(), Is.EqualTo(live.Summary()));
        }

        [Test]
        public void TheFrameRate_DoesNotChangeTheGame()
        {
            // The same 80 steps, played as frames of 2 steps and as frames of 1 step: commands land on the same steps.
            Game coarse = PlayLive(Seed, 2);
            Game fine = PlayLive(Seed, 1);

            Assert.That(fine.Summary(), Is.EqualTo(coarse.Summary()));
        }

        [Test]
        public void Restoring_AClockStateAndARandomState_ContinuesTheSameGame()
        {
            Game live = PlayLive(Seed, StepsPerFrame);
            ClockState clockState = live.Clock.Capture();
            ulong randomState = live.Random.State;
            string eventsBefore = string.Join(";", live.World.EventLog);

            Game resumed = new Game(0);
            Array.Copy(live.World.States, resumed.World.States, HostCount);
            resumed.Clock.Restore(clockState);
            resumed.Random.Restore(randomState);
            live.Loop.RunFrame(10 * StepSeconds);
            resumed.Loop.RunFrame(10 * StepSeconds);

            Assert.That(string.Join(",", resumed.World.States), Is.EqualTo(string.Join(",", live.World.States)));
            Assert.That(resumed.Random.State, Is.EqualTo(live.Random.State));
            Assert.That(eventsBefore, Is.Not.Empty);
        }
    }
}
