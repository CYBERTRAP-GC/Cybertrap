namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>One router, firewall or VPN gateway, in the device band of its site.</summary>
    public sealed class DeviceNode
    {
        public DeviceNode(int deviceIndex, MapRect bounds)
        {
            DeviceIndex = deviceIndex;
            Bounds = bounds;
        }

        public int DeviceIndex { get; }
        public MapRect Bounds { get; }
    }
}
