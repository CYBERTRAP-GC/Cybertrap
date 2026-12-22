using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// The alerts the engine raises on its own (US25): when a host reaches a state the script names,
    /// the SOC is told. Releasing a host from isolation says nothing new, so it raises nothing.
    /// Detection is immediate for now: how late a tool notices is balance data, not decided yet.
    /// </summary>
    public sealed class HostStateAlerts : IDisposable
    {
        private readonly IEventStream _events;
        private readonly IReadOnlyDictionary<HostState, string> _alertByState;
        private readonly AlertDesk _desk;
        private readonly IDisposable _subscription;

        public HostStateAlerts(IEventStream events, IReadOnlyDictionary<HostState, string> alertByState, AlertDesk desk)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _alertByState = alertByState ?? throw new ArgumentNullException(nameof(alertByState));
            _desk = desk ?? throw new ArgumentNullException(nameof(desk));
            _subscription = events.Subscribe<HostStateChanged>(OnHostStateChanged);
        }

        public void Dispose()
        {
            _subscription.Dispose();
        }

        private void OnHostStateChanged(HostStateChanged change)
        {
            if (change.Previous != HostState.Isolated && _alertByState.TryGetValue(change.Current, out string alertId))
            {
                _desk.Raise(alertId, change.HostIndex, _events.CurrentStep);
            }
        }
    }
}
