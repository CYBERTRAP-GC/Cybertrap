namespace Cybertrap.Core.Events
{
    /// <summary>An alert reached the SOC alert feed (bound to a host, or to none).</summary>
    public readonly struct AlertRaised : IGameEvent
    {
        /// <summary>HostIndex of an alert that is not about one host.</summary>
        public const int NoHost = -1;

        public AlertRaised(int number, string alertId, int hostIndex)
        {
            Number = number;
            AlertId = alertId;
            HostIndex = hostIndex;
        }

        /// <summary>Number of the entry in the alert feed, counted from 1.</summary>
        public int Number { get; }

        /// <summary>Id of the alert in the alert catalog (a data file, never a text).</summary>
        public string AlertId { get; }

        public int HostIndex { get; }
    }
}
