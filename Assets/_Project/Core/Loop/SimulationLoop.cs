using System;
using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Randomness;

namespace Cybertrap.Core.Loop
{
    /// <summary>
    /// Runs the simulation. Each frame the session calls <see cref="RunFrame"/> with the real time that
    /// passed, and it does, in this order:
    /// <list type="number">
    /// <item>runs the queued commands (they run between steps, so a paused clock can be resumed) and delivers their events,</item>
    /// <item>asks the clock how many steps are due,</item>
    /// <item>for each step: runs every system, phase by phase (see <see cref="SimulationPhase"/>), then delivers the events of the step.</item>
    /// </list>
    /// Events are delivered until none is left, so between two frames nothing is waiting and the game
    /// can be saved.
    /// With the same seed and the same commands at the same steps, a run gives the same result.
    /// If a system throws, the exception goes to the caller and the steps still due in that frame are lost:
    /// the world is then in an unknown state, which is a bug to fix, not something to recover from.
    /// </summary>
    public sealed class SimulationLoop
    {
        private static readonly SimulationPhase[] Phases = (SimulationPhase[])Enum.GetValues(typeof(SimulationPhase));

        private readonly GameClock _clock;
        private readonly CommandBus _commands;
        private readonly EventBus _events;
        private readonly SimRandom _random;
        private readonly List<ISimulationSystem>[] _systemsByPhase;
        private bool _isRunning;

        public SimulationLoop(GameClock clock, CommandBus commands, EventBus events, SimRandom random)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _systemsByPhase = new List<ISimulationSystem>[Phases.Length];
            for (int i = 0; i < _systemsByPhase.Length; i++)
            {
                _systemsByPhase[i] = new List<ISimulationSystem>();
            }
        }

        /// <summary>The phases in the order they run each step.</summary>
        public static IReadOnlyList<SimulationPhase> PhaseOrder => Phases;

        /// <summary>
        /// Adds a system to a phase. Within a phase, systems run in the order they were added.
        /// Not allowed while a frame is running.
        /// </summary>
        public void AddSystem(SimulationPhase phase, ISimulationSystem system)
        {
            if (system == null)
            {
                throw new ArgumentNullException(nameof(system));
            }

            if (!Enum.IsDefined(typeof(SimulationPhase), phase))
            {
                throw new ArgumentOutOfRangeException(nameof(phase), phase, "unknown phase");
            }

            if (_isRunning)
            {
                throw new InvalidOperationException("Systems cannot be added while the simulation is running.");
            }

            _systemsByPhase[(int)phase].Add(system);
        }

        /// <summary>Runs one frame and returns how many steps it ran.</summary>
        /// <param name="realSeconds">Real time since the previous frame, as the clock expects it.</param>
        public int RunFrame(double realSeconds)
        {
            if (_isRunning)
            {
                throw new InvalidOperationException("RunFrame was called while the simulation is running.");
            }

            _isRunning = true;
            try
            {
                _commands.ExecutePending();
                long completed = _clock.StepCount;
                _events.FlushUntilEmpty(completed);
                int steps = _clock.Advance(realSeconds);
                for (int i = 1; i <= steps; i++)
                {
                    RunStep(completed + i);
                }

                return steps;
            }
            finally
            {
                _isRunning = false;
            }
        }

        private void RunStep(long step)
        {
            var context = new StepContext(step, _random, _events, _commands);
            for (int phase = 0; phase < _systemsByPhase.Length; phase++)
            {
                List<ISimulationSystem> systems = _systemsByPhase[phase];
                for (int i = 0; i < systems.Count; i++)
                {
                    systems[i].Step(context);
                }
            }

            _events.FlushUntilEmpty(step);
        }
    }
}
