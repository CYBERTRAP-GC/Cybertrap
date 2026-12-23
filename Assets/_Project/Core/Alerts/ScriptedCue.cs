namespace Cybertrap.Core.Alerts
{
    /// <summary>Something that happens at a set time of the game: an alert, an action on a host, or both.</summary>
    public sealed class ScriptedCue
    {
        public ScriptedCue(long atGameSeconds, int hostIndex, string alertId, ScriptedHostAction hostAction)
        {
            AtGameSeconds = atGameSeconds;
            HostIndex = hostIndex;
            AlertId = alertId;
            HostAction = hostAction;
        }

        public long AtGameSeconds { get; }

        /// <summary>Index of the host in the IT model, or <see cref="Events.AlertRaised.NoHost"/>.</summary>
        public int HostIndex { get; }

        /// <summary>The alert to raise, or null when the cue only acts on the host.</summary>
        public string AlertId { get; }

        public ScriptedHostAction HostAction { get; }
    }
}
