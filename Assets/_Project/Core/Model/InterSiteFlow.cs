using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    /// <summary>
    /// Traffic allowed from a VLAN of one site to a VLAN of another through an inter-site link. It stops
    /// when the link is cut. One direction only: the way back is another flow.
    /// </summary>
    public sealed class InterSiteFlow
    {
        public InterSiteFlow(int fromVlan, int toVlan, int linkIndex, IReadOnlyList<string> protocols)
        {
            FromVlan = fromVlan;
            ToVlan = toVlan;
            LinkIndex = linkIndex;
            Protocols = protocols;
        }

        public int FromVlan { get; }
        public int ToVlan { get; }
        public int LinkIndex { get; }
        public IReadOnlyList<string> Protocols { get; }
    }
}
