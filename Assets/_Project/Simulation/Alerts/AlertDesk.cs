using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// The only writer of the alert feed. Every source (scenario, engine, later the attacker) raises an
    /// alert here: it is recorded with its number and step, and <see cref="AlertRaised"/> is queued.
    /// </summary>
    public sealed class AlertDesk : IAlertFeed
    {
        private readonly List<AlertEntry> _entries = new List<AlertEntry>();
        private readonly AlertCatalog _catalog;
        private readonly int _hostCount;
        private readonly IEventPublisher _events;

        public AlertDesk(AlertCatalog catalog, int hostCount, IEventPublisher events)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            if (hostCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hostCount), hostCount, "cannot be negative");
            }

            _hostCount = hostCount;
        }

        public int Count => _entries.Count;

        public AlertEntry At(int index)
        {
            return _entries[index];
        }

        /// <param name="alertId">Id in the catalog.</param>
        /// <param name="hostIndex">The host it is about, or <see cref="AlertRaised.NoHost"/>.</param>
        /// <param name="step">The simulation step it is raised at.</param>
        /// <returns>The number of the new entry.</returns>
        public int Raise(string alertId, int hostIndex, long step)
        {
            if (!_catalog.Contains(alertId))
            {
                throw new ArgumentException($"Unknown alert id '{alertId}'.", nameof(alertId));
            }

            if (hostIndex != AlertRaised.NoHost && (hostIndex < 0 || hostIndex >= _hostCount))
            {
                throw new ArgumentOutOfRangeException(nameof(hostIndex), hostIndex, "unknown host");
            }

            var entry = new AlertEntry(_entries.Count + 1, alertId, hostIndex, step);
            _entries.Add(entry);
            _events.Publish(new AlertRaised(entry.Number, alertId, hostIndex));
            return entry.Number;
        }
    }
}
