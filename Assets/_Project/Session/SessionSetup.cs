using Cybertrap.Core.Alerts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Market;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;

namespace Cybertrap.Session
{
    /// <summary>What a game is built from: the loaded data files, the seed and the mode.</summary>
    public sealed class SessionSetup
    {
        public ItModel Model { get; set; }

        public AlertCatalog Catalog { get; set; }

        public AlertScript Script { get; set; }

        public ClockSettings Clock { get; set; }

        public PropagationSettings Propagation { get; set; }

        public EconomySettings Economy { get; set; }

        public ulong Seed { get; set; }

        /// <summary>Only the trainer pauses and changes the speed (ADR 0003).</summary>
        public bool TeamMode { get; set; }
    }
}
