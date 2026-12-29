using System.Collections.Generic;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>A captured <see cref="AlertDesk"/>: the feed in order, the place in the list gives the number.</summary>
    public sealed class AlertDeskState
    {
        public List<SavedAlert> Alerts { get; set; }
    }
}
