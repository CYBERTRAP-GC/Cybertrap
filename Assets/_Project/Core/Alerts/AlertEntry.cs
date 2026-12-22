namespace Cybertrap.Core.Alerts
{
    /// <summary>One alert that was raised during the game: which one, about which host, and when.</summary>
    public readonly struct AlertEntry
    {
        public AlertEntry(int number, string alertId, int hostIndex, long step)
        {
            Number = number;
            AlertId = alertId;
            HostIndex = hostIndex;
            Step = step;
        }

        /// <summary>Unique in the game, counted from 1: it tells apart two alerts of the same kind on a host.</summary>
        public int Number { get; }

        /// <summary>Id in the alert catalog.</summary>
        public string AlertId { get; }

        /// <summary>Index of the host in the IT model, or <see cref="Events.AlertRaised.NoHost"/>.</summary>
        public int HostIndex { get; }

        /// <summary>The simulation step it was raised at.</summary>
        public long Step { get; }
    }
}
