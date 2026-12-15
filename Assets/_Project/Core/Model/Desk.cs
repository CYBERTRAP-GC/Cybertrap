namespace Cybertrap.Core.Model
{
    /// <summary>A desk stands for a group of hosts on a floor (decision D9).</summary>
    public sealed class Desk
    {
        public Desk(int index, string id, int siteIndex, string zone)
        {
            Index = index;
            Id = id;
            SiteIndex = siteIndex;
            Zone = zone;
        }

        public int Index { get; }
        public string Id { get; }
        public int SiteIndex { get; }
        public string Zone { get; }
    }
}
