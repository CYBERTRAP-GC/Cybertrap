namespace Cybertrap.Core.Model
{
    public sealed class NetworkLink
    {
        public NetworkLink(int index, string id, LinkKind kind, int deviceA, int deviceB)
        {
            Index = index;
            Id = id;
            Kind = kind;
            DeviceA = deviceA;
            DeviceB = deviceB;
        }

        public int Index { get; }
        public string Id { get; }
        public LinkKind Kind { get; }
        public int DeviceA { get; }
        public int DeviceB { get; }
    }
}
