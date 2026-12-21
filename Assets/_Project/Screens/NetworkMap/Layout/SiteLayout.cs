using System.Collections.Generic;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>One site laid out on its own, from its top left corner. The builder then moves it.</summary>
    internal sealed class SiteLayout
    {
        public SiteLayout(int siteIndex, bool isHub, float width, float height)
        {
            SiteIndex = siteIndex;
            IsHub = isHub;
            Width = width;
            Height = height;
        }

        public int SiteIndex { get; }
        public bool IsHub { get; }
        public float Width { get; }
        public float Height { get; }
        public List<VlanNode> Vlans { get; } = new List<VlanNode>();
        public List<DeviceNode> Devices { get; } = new List<DeviceNode>();
        public List<HostBlock> HostBlocks { get; } = new List<HostBlock>();
    }
}
