using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Labels
{
    /// <summary>The keys of the text table used by the Network screen. The texts are in Data/Localization.</summary>
    public static class NetworkMapTextKeys
    {
        public const string LevelGroup = "netmap.level.group";
        public const string LevelEquipment = "netmap.level.equipment";
        public const string LevelVlan = "netmap.level.vlan";
        public const string Help = "netmap.help";
        public const string SiteSummary = "netmap.site.summary";
        public const string VlanTitle = "netmap.vlan.title";
        public const string HostCountOne = "netmap.host_group.count_one";
        public const string HostCountMany = "netmap.host_group.count_many";
        public const string ServerCountOne = "netmap.server.count_one";
        public const string ServerCountMany = "netmap.server.count_many";

        private const string VlanKindPrefix = "netmap.vlan_kind.";
        private const string DeviceKindPrefix = "netmap.device_kind.";
        private const string HostRolePrefix = "netmap.host_role.";

        public static string ForVlanKind(VlanKind kind)
        {
            switch (kind)
            {
                case VlanKind.Users: return VlanKindPrefix + "users";
                case VlanKind.Servers: return VlanKindPrefix + "servers";
                case VlanKind.Dmz: return VlanKindPrefix + "dmz";
                default: return VlanKindPrefix + "management";
            }
        }

        public static string ForDeviceKind(DeviceKind kind)
        {
            switch (kind)
            {
                case DeviceKind.Router: return DeviceKindPrefix + "router";
                case DeviceKind.Firewall: return DeviceKindPrefix + "firewall";
                default: return DeviceKindPrefix + "vpn_gateway";
            }
        }

        public static string ForHostRole(HostRole role)
        {
            switch (role)
            {
                case HostRole.Workstation: return HostRolePrefix + "workstation";
                case HostRole.Server: return HostRolePrefix + "server";
                case HostRole.DomainController: return HostRolePrefix + "domain_controller";
                case HostRole.Backup: return HostRolePrefix + "backup";
                default: return HostRolePrefix + "ai_agent";
            }
        }

        public static string ForHostCount(int count)
        {
            return IsSingular(count) ? HostCountOne : HostCountMany;
        }

        public static string ForServerCount(int count)
        {
            return IsSingular(count) ? ServerCountOne : ServerCountMany;
        }

        // French rule: 0 and 1 take the singular ("0 serveur", "1 poste").
        private static bool IsSingular(int count)
        {
            return count <= 1;
        }

        /// <summary>Every key the screen can ask for, so a test can check the text file has them all.</summary>
        public static IEnumerable<string> All()
        {
            yield return LevelGroup;
            yield return LevelEquipment;
            yield return LevelVlan;
            yield return Help;
            yield return SiteSummary;
            yield return VlanTitle;
            yield return HostCountOne;
            yield return HostCountMany;
            yield return ServerCountOne;
            yield return ServerCountMany;
            foreach (VlanKind kind in System.Enum.GetValues(typeof(VlanKind)))
            {
                yield return ForVlanKind(kind);
            }

            foreach (DeviceKind kind in System.Enum.GetValues(typeof(DeviceKind)))
            {
                yield return ForDeviceKind(kind);
            }

            foreach (HostRole role in System.Enum.GetValues(typeof(HostRole)))
            {
                yield return ForHostRole(role);
            }
        }
    }
}
