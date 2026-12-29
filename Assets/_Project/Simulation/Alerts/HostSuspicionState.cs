using System.Collections.Generic;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>The hosts whose suspicion was raised by a verdict, in order.</summary>
    public sealed class HostSuspicionState
    {
        public List<int> Flagged { get; set; }
    }
}
