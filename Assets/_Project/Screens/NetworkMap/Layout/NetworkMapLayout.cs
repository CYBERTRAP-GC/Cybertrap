using System.Collections.Generic;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Where everything of the IT model goes on the Network screen. Sites, VLANs and devices are
    /// listed in model order, so <c>Vlans[i]</c> is the box of the VLAN of index i.
    /// </summary>
    public sealed class NetworkMapLayout
    {
        /// <summary>Index used when an edge has no network link.</summary>
        public const int None = -1;

        public NetworkMapLayout(
            IReadOnlyList<SiteNode> sites, IReadOnlyList<VlanNode> vlans, IReadOnlyList<DeviceNode> devices,
            IReadOnlyList<HostBlock> hostBlocks, IReadOnlyList<MapEdge> edges, MapRect bounds)
        {
            Sites = sites;
            Vlans = vlans;
            Devices = devices;
            HostBlocks = hostBlocks;
            Edges = edges;
            Bounds = bounds;
        }

        public IReadOnlyList<SiteNode> Sites { get; }
        public IReadOnlyList<VlanNode> Vlans { get; }
        public IReadOnlyList<DeviceNode> Devices { get; }
        public IReadOnlyList<HostBlock> HostBlocks { get; }
        public IReadOnlyList<MapEdge> Edges { get; }

        /// <summary>The rectangle that holds every site.</summary>
        public MapRect Bounds { get; }
    }
}
