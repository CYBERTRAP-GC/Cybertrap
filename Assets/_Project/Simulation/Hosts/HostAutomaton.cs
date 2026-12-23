using System;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;

namespace Cybertrap.Simulation.Hosts
{
    /// <summary>
    /// Moves hosts from one state to another and tells everyone through <see cref="HostStateChanged"/>.
    /// It is the only writer of the host table. Propagation, the attacker, the action queue and the
    /// scenario all go through <see cref="TryApply"/>, so the rules live in one place (<see cref="HostTransitions"/>).
    /// It holds no timer and no probability: when a trigger happens is the caller's business.
    /// </summary>
    public sealed class HostAutomaton
    {
        private readonly HostTable _table;
        private readonly IEventPublisher _events;

        public HostAutomaton(HostTable table, IEventPublisher events)
        {
            _table = table ?? throw new ArgumentNullException(nameof(table));
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <summary>
        /// Applies a trigger to a host. When the host accepts it, its state changes and the event is queued
        /// (it reaches listeners at the end of the step); when it does not, nothing happens.
        /// </summary>
        /// <returns>True when the host changed state.</returns>
        public bool TryApply(int hostIndex, HostTrigger trigger)
        {
            HostState current = _table.StateOf(hostIndex);
            HostState beforeIsolation = _table.StateBeforeIsolation(hostIndex);
            if (!HostTransitions.TryResolve(current, trigger, beforeIsolation, out HostState next))
            {
                return false;
            }

            // Only the state an isolated host will come back to is remembered, and only while it is cut off.
            HostState remembered = next == HostState.Isolated ? current : HostState.Healthy;
            _table.Set(hostIndex, next, remembered);
            _events.Publish(new HostStateChanged(hostIndex, current, next));
            return true;
        }
    }
}
