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

        public HostTableState Capture()
        {
            var state = new HostTableState
            {
                States = new byte[Count],
                StatesBeforeIsolation = new byte[Count],
            };
            for (int i = 0; i < Count; i++)
            {
                state.States[i] = (byte)_states[i];
                state.StatesBeforeIsolation[i] = (byte)_statesBeforeIsolation[i];
            }

            return state;
        }

        /// <summary>Takes a captured table back. It publishes nothing: nothing happened to the hosts.</summary>
        public void Restore(HostTableState state)
        {
            if (state?.States?.Length != Count || state.StatesBeforeIsolation?.Length != Count)
            {
                throw new ArgumentException($"the saved hosts are not the {Count} of this model", nameof(state));
            }

            for (int i = 0; i < Count; i++)
            {
                if (!Enum.IsDefined(typeof(HostState), (HostState)state.States[i])
                    || !Enum.IsDefined(typeof(HostState), (HostState)state.StatesBeforeIsolation[i]))
                {
                    throw new ArgumentException($"host {i} has an unknown state", nameof(state));
                }
            }

            for (int i = 0; i < Count; i++)
            {
                _states[i] = (HostState)state.States[i];
                _statesBeforeIsolation[i] = (HostState)state.StatesBeforeIsolation[i];
            }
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
