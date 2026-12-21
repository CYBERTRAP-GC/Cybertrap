namespace Cybertrap.Core.Events
{
    /// <summary>An alert reached the SOC alert feed (bound to a host, or to none).</summary>
    public readonly struct AlertRaised : IGameEvent
    {
        /// <summary>HostIndex of an alert that is not about one host.</summary>
        public const int NoHost = -1;

        public AlertRaised(string alertId, int hostIndex)
        {
            AlertId = alertId;
            HostIndex = hostIndex;
        }

        /// <summary>Id of the alert in the alert catalog (a data file, never a text).</summary>
        public string AlertId { get; }

        public int HostIndex { get; }
    }
}
