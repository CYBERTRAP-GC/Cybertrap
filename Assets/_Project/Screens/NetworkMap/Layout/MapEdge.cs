namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>A line of the map between two nodes.</summary>
    public sealed class MapEdge
    {
        public MapEdge(MapEdgeKind kind, int linkIndex, int deviceIndex, int otherIndex, MapPoint from, MapPoint to)
        {
            Kind = kind;
            LinkIndex = linkIndex;
            DeviceIndex = deviceIndex;
            OtherIndex = otherIndex;
            From = from;
            To = to;
        }

        public MapEdgeKind Kind { get; }

        /// <summary>The network link drawn, or <see cref="NetworkMapLayout.None"/> for a VLAN attachment.</summary>
        public int LinkIndex { get; }

        /// <summary>The device at the start of the line.</summary>
        public int DeviceIndex { get; }

        /// <summary>The device at the end of a link, or the VLAN of an attachment.</summary>
        public int OtherIndex { get; }

        public MapPoint From { get; }
        public MapPoint To { get; }
    }
}
