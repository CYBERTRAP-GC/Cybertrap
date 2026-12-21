using System.Collections.Generic;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>A line of the map between two nodes, straight or with right-angle bends.</summary>
    public sealed class MapEdge
    {
        public MapEdge(MapEdgeKind kind, int linkIndex, int deviceIndex, int otherIndex, IReadOnlyList<MapPoint> points)
        {
            Kind = kind;
            LinkIndex = linkIndex;
            DeviceIndex = deviceIndex;
            OtherIndex = otherIndex;
            Points = points;
        }

        public MapEdgeKind Kind { get; }

        /// <summary>The network link drawn, or <see cref="NetworkMapLayout.None"/> for a VLAN attachment.</summary>
        public int LinkIndex { get; }

        /// <summary>The device at the start of the line.</summary>
        public int DeviceIndex { get; }

        /// <summary>The device at the end of a link, or the VLAN of an attachment.</summary>
        public int OtherIndex { get; }

        /// <summary>The corners of the line, from the start to the end: two points for a straight line.</summary>
        public IReadOnlyList<MapPoint> Points { get; }

        public MapPoint From => Points[0];
        public MapPoint To => Points[Points.Count - 1];
    }
}
