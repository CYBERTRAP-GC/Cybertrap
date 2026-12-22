namespace Cybertrap.Core.Alerts
{
    /// <summary>One alert of the catalog: what the SOC can be told, as written in the data file.</summary>
    public sealed class AlertDefinition
    {
        public AlertDefinition(string id, string text, string source, AlertSeverity severity, bool isTruePositive)
        {
            Id = id;
            Text = text;
            Source = source;
            Severity = severity;
            IsTruePositive = isTruePositive;
        }

        public string Id { get; }

        /// <summary>The text shown in the feed. It is content, written in the catalog file.</summary>
        public string Text { get; }

        /// <summary>The tool that raised it (EDR, firewall, SIEM...), as written in the catalog file.</summary>
        public string Source { get; }

        public AlertSeverity Severity { get; }

        /// <summary>The truth of the alert. A screen never shows it: it is what the debrief compares to (T038).</summary>
        public bool IsTruePositive { get; }
    }
}
