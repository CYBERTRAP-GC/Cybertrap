namespace Cybertrap.Core.Model
{
    public sealed class Vlan
    {
        public Vlan(int index, string id, int siteIndex, int tag, string subnet, VlanKind kind)
        {
            Index = index;
            Id = id;
            SiteIndex = siteIndex;
            Tag = tag;
            Subnet = subnet;
            Kind = kind;
        }

        public int Index { get; }
        public string Id { get; }
        public int SiteIndex { get; }
        public int Tag { get; }
        public string Subnet { get; }
        public VlanKind Kind { get; }
    }
}
