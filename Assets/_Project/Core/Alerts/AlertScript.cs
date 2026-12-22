using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Core.Alerts
{
    /// <summary>
    /// Where the alerts of a game come from until the scenario sequencer exists (T047): a timed list of
    /// cues, and the alert the SOC gets when a host reaches a state.
    /// </summary>
    public sealed class AlertScript
    {
        public AlertScript(IReadOnlyList<ScriptedCue> cues, IReadOnlyDictionary<HostState, string> alertByHostState)
        {
            Cues = cues ?? throw new ArgumentNullException(nameof(cues));
            AlertByHostState = alertByHostState ?? throw new ArgumentNullException(nameof(alertByHostState));
        }

        /// <summary>In time order.</summary>
        public IReadOnlyList<ScriptedCue> Cues { get; }

        public IReadOnlyDictionary<HostState, string> AlertByHostState { get; }
    }
}
