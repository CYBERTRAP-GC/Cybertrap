using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    public sealed class Device
    {
        public Device(int index, string id, int siteIndex, DeviceKind kind, IReadOnlyList<int> vlanIndexes)
        {
            Index = index;
            Id = id;
            SiteIndex = siteIndex;
            Kind = kind;
            VlanIndexes = vlanIndexes;
        }

        public int Index { get; }
        public string Id { get; }
        public int SiteIndex { get; }
        public DeviceKind Kind { get; }

        /// <summary>The VLANs attached to this device.</summary>
        public IReadOnlyList<int> VlanIndexes { get; }
    }
}
