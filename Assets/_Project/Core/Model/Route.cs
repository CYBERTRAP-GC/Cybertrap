namespace Cybertrap.Core.Model
{
    /// <summary>Traffic allowed from one VLAN to another through a device.</summary>
    public sealed class Route
    {
        public Route(int fromVlan, int toVlan, int viaDevice)
        {
            FromVlan = fromVlan;
            ToVlan = toVlan;
            ViaDevice = viaDevice;
        }

        public int FromVlan { get; }
        public int ToVlan { get; }
        public int ViaDevice { get; }
    }
}
