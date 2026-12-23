using System;
using Cybertrap.Core.Model;

namespace Cybertrap.Simulation.Hosts
{
    /// <summary>
    /// The state of every host, as plain arrays indexed like the IT model (no object per host).
    /// Everyone reads it through <see cref="IHostStates"/>; only <see cref="HostAutomaton"/> writes it.
    /// </summary>
    public sealed class HostTable : IHostStates
    {
        private readonly HostState[] _states;
        private readonly HostState[] _statesBeforeIsolation;

        /// <summary>Starts with every host healthy.</summary>
        public HostTable(int hostCount)
        {
            if (hostCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hostCount), hostCount, "the host count cannot be negative");
            }

            _states = new HostState[hostCount];
            _statesBeforeIsolation = new HostState[hostCount];
        }

        public int Count => _states.Length;

        public HostState StateOf(int hostIndex)
        {
            CheckIndex(hostIndex);
            return _states[hostIndex];
        }

        internal HostState StateBeforeIsolation(int hostIndex)
        {
            CheckIndex(hostIndex);
            return _statesBeforeIsolation[hostIndex];
        }

        internal void Set(int hostIndex, HostState state, HostState stateBeforeIsolation)
        {
            CheckIndex(hostIndex);
            _states[hostIndex] = state;
            _statesBeforeIsolation[hostIndex] = stateBeforeIsolation;
        }

        private void CheckIndex(int hostIndex)
        {
            if (hostIndex < 0 || hostIndex >= _states.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(hostIndex), hostIndex, "no such host");
            }
        }
    }
}
