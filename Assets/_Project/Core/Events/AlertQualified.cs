using Cybertrap.Core.Alerts;

namespace Cybertrap.Core.Events
{
    /// <summary>The verdict on an alert changed. The scenario and the debriefing can listen to it.</summary>
    public readonly struct AlertQualified : IGameEvent
    {
        public AlertQualified(int number, string alertId, int hostIndex, AlertVerdict verdict)
        {
            Number = number;
            AlertId = alertId;
            HostIndex = hostIndex;
            Verdict = verdict;
        }

        public int Number { get; }

        public string AlertId { get; }

        /// <summary>The host the alert is about, or <see cref="AlertRaised.NoHost"/>.</summary>
        public int HostIndex { get; }

        public AlertVerdict Verdict { get; }
    }
}
