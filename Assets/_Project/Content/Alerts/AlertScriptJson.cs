using System.Collections.Generic;

namespace Cybertrap.Content.Alerts
{
    /// <summary>The shape of the alert script file, before it is checked against the catalog and the IT model.</summary>
    public sealed class AlertScriptJson
    {
        public int SchemaVersion { get; set; }

        public string Description { get; set; }

        /// <summary>Alert id by host state name.</summary>
        public Dictionary<string, string> AlertOnHostState { get; set; }

        public List<CueJson> Cues { get; set; }

        public sealed class CueJson
        {
            public long AtGameSeconds { get; set; }

            public string Host { get; set; }

            public string Alert { get; set; }

            public string Action { get; set; }
        }
    }
}
