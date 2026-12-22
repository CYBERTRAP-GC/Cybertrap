using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Alerts
{
    /// <summary>Every alert the game can raise, by id. Loaded from the data files, never changed during a game.</summary>
    public sealed class AlertCatalog
    {
        // Lookup only, never enumerated.
        private readonly Dictionary<string, AlertDefinition> _byId =
            new Dictionary<string, AlertDefinition>(StringComparer.Ordinal);

        public AlertCatalog(IReadOnlyList<AlertDefinition> alerts)
        {
            Alerts = alerts ?? throw new ArgumentNullException(nameof(alerts));
            for (int i = 0; i < alerts.Count; i++)
            {
                if (_byId.ContainsKey(alerts[i].Id))
                {
                    throw new ArgumentException($"Duplicate alert id '{alerts[i].Id}'.", nameof(alerts));
                }

                _byId.Add(alerts[i].Id, alerts[i]);
            }
        }

        public IReadOnlyList<AlertDefinition> Alerts { get; }

        public bool Contains(string id)
        {
            return id != null && _byId.ContainsKey(id);
        }

        public AlertDefinition Get(string id)
        {
            if (!Contains(id))
            {
                throw new KeyNotFoundException($"Unknown alert id '{id}'.");
            }

            return _byId[id];
        }
    }
}
