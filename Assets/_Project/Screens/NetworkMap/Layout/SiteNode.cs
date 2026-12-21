namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>The box of one site on the map.</summary>
    public sealed class SiteNode
    {
        public SiteNode(int siteIndex, bool isHub, MapRect bounds)
        {
            SiteIndex = siteIndex;
            IsHub = isHub;
            Bounds = bounds;
        }

        public int SiteIndex { get; }

        /// <summary>
        /// True for the head office: the site with the most VPN links, drawn in the centre with its VLANs.
        /// The other sites are drawn compact, their VLAN boxes only at the closest zoom.
        /// </summary>
        public bool IsHub { get; }

        public MapRect Bounds { get; }
    }
}
