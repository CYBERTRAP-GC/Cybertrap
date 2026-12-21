using System;
using Cybertrap.Core.Model;

namespace Cybertrap.Simulation.Hosts
{
    /// <summary>
    /// The rules of the host automaton, in one table: for a state and a trigger, where the host goes.
    /// An empty cell means the host does not accept the trigger. The GDD names the five states but not
    /// the transitions between them, so this table is a first version chosen by the lead dev, open to change when the game needs it.
    /// </summary>
    public static class HostTransitions
    {
        private static readonly int StateCount = Enum.GetValues(typeof(HostState)).Length;
        private static readonly int TriggerCount = Enum.GetValues(typeof(HostTrigger)).Length;

        // One row per state, one column per trigger. Isolated + Release is not in the table:
        // it goes back to the state the host had before it was cut off.
        private static readonly HostState?[,] Table = BuildTable();

        /// <summary>
        /// Finds where a host goes. <paramref name="stateBeforeIsolation"/> only matters when the host is
        /// isolated: releasing it brings it back to that state (an infected host stays infected).
        /// </summary>
        /// <returns>False when the host does not accept the trigger in its current state.</returns>
        public static bool TryResolve(
            HostState current, HostTrigger trigger, HostState stateBeforeIsolation, out HostState next)
        {
            CheckDefined(current, trigger);
            if (current == HostState.Isolated && trigger == HostTrigger.Release)
            {
                next = stateBeforeIsolation;
                return true;
            }

            HostState? target = Table[(int)current, (int)trigger];
            next = target ?? current;
            return target.HasValue;
        }

        private static void CheckDefined(HostState state, HostTrigger trigger)
        {
            if (!Enum.IsDefined(typeof(HostState), state))
            {
                throw new ArgumentOutOfRangeException(nameof(state), state, "unknown host state");
            }

            if (!Enum.IsDefined(typeof(HostTrigger), trigger))
            {
                throw new ArgumentOutOfRangeException(nameof(trigger), trigger, "unknown host trigger");
            }
        }

        private static HostState?[,] BuildTable()
        {
            var table = new HostState?[StateCount, TriggerCount];
            Allow(table, HostState.Healthy, HostTrigger.Flag, HostState.Suspect);
            Allow(table, HostState.Healthy, HostTrigger.Infect, HostState.Infected);
            Allow(table, HostState.Healthy, HostTrigger.Isolate, HostState.Isolated);

            Allow(table, HostState.Suspect, HostTrigger.Clear, HostState.Healthy);
            Allow(table, HostState.Suspect, HostTrigger.Infect, HostState.Infected);
            Allow(table, HostState.Suspect, HostTrigger.Isolate, HostState.Isolated);
            Allow(table, HostState.Suspect, HostTrigger.Clean, HostState.Healthy);

            Allow(table, HostState.Infected, HostTrigger.Encrypt, HostState.Encrypted);
            Allow(table, HostState.Infected, HostTrigger.Isolate, HostState.Isolated);
            Allow(table, HostState.Infected, HostTrigger.Clean, HostState.Healthy);

            Allow(table, HostState.Encrypted, HostTrigger.Isolate, HostState.Isolated);
            Allow(table, HostState.Encrypted, HostTrigger.Clean, HostState.Healthy);
            return table;
        }

        private static void Allow(HostState?[,] table, HostState from, HostTrigger trigger, HostState to)
        {
            table[(int)from, (int)trigger] = to;
        }
    }
}
