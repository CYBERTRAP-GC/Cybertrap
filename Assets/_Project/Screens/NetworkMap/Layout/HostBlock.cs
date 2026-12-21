namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// What the map draws for hosts: a group of workstations or a single host. The map never draws
    /// one object per workstation, so the size of the company does not change the cost of the screen.
    /// </summary>
    public sealed class HostBlock
    {
        public HostBlock(HostBlockKind kind, int vlanIndex, int deskIndex, int firstHostIndex, int hostCount, MapRect bounds)
        {
            Kind = kind;
            VlanIndex = vlanIndex;
            DeskIndex = deskIndex;
            FirstHostIndex = firstHostIndex;
            HostCount = hostCount;
            Bounds = bounds;
        }

        public HostBlockKind Kind { get; }
        public int VlanIndex { get; }
        public int DeskIndex { get; }

        /// <summary>The host drawn alone, or the first host of the group, in model order.</summary>
        public int FirstHostIndex { get; }

        public int HostCount { get; }
        public MapRect Bounds { get; }

        public HostBlock WithBounds(MapRect bounds)
        {
            return new HostBlock(Kind, VlanIndex, DeskIndex, FirstHostIndex, HostCount, bounds);
        }
    }
}
