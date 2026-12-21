namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>The box of one site on the map.</summary>
    public sealed class SiteNode
    {
        public SiteNode(int siteIndex, MapRect bounds)
        {
            SiteIndex = siteIndex;
            Bounds = bounds;
        }

        public int SiteIndex { get; }
        public MapRect Bounds { get; }
    }
}
