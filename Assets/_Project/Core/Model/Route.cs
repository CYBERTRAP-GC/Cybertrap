using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    /// <summary>Traffic allowed from one VLAN to another through a device, inside one site.</summary>
    public sealed class Route
    {
        public Route(int fromVlan, int toVlan, int viaDevice, IReadOnlyList<string> protocols)
        {
            FromVlan = fromVlan;
            ToVlan = toVlan;
            ViaDevice = viaDevice;
            Protocols = protocols;
        }

        public int FromVlan { get; }
        public int ToVlan { get; }
        public int ViaDevice { get; }

        /// <summary>What goes through, by technical name (SMB, RDP...). Empty when the file does not say.</summary>
        public IReadOnlyList<string> Protocols { get; }
    }
}
