using Cybertrap.Core.Alerts;

namespace Cybertrap.Simulation.Alerts
{
    public sealed class SavedAlert
    {
        public string Alert { get; set; }

        public int Host { get; set; }

        public long Step { get; set; }

        public AlertVerdict Verdict { get; set; }
    }
}
