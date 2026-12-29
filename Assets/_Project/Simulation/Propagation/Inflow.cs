using System.Collections.Generic;

namespace Cybertrap.Simulation.Propagation
{
    /// <summary>One way the attack can come into a VLAN.</summary>
    internal readonly struct Inflow
    {
        public Inflow(int sourceVlan, double rate, IReadOnlyList<int> links)
        {
            SourceVlan = sourceVlan;
            Rate = rate;
            Links = links;
        }

        public int SourceVlan { get; }

        public double Rate { get; }

        /// <summary>The inter-site links that carry it: it needs one of them. Null inside a site.</summary>
        public IReadOnlyList<int> Links { get; }

        public bool IsOpen(LinkStates states)
        {
            return Links == null || states.AnyOpen(Links);
        }
    }
}
