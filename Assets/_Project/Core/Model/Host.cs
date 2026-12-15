using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    public sealed class Host
    {
        public Host(
            int index, string id, int siteIndex, int vlanIndex, int deskIndex, HostRole role,
            IReadOnlyList<int> reachFromVlans)
        {
            Index = index;
            Id = id;
            SiteIndex = siteIndex;
            VlanIndex = vlanIndex;
            DeskIndex = deskIndex;
            Role = role;
            ReachFromVlans = reachFromVlans;
        }

        public int Index { get; }

        /// <summary>The host name, unique in the model.</summary>
        public string Id { get; }

        public int SiteIndex { get; }
        public int VlanIndex { get; }
        public int DeskIndex { get; }
        public HostRole Role { get; }

        /// <summary>VLANs allowed to reach this host. Empty means the routes decide.</summary>
        public IReadOnlyList<int> ReachFromVlans { get; }
    }
}
