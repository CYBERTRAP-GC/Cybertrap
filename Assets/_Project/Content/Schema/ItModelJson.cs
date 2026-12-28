using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Content.Schema
{
    /// <summary>
    /// The IT model file as written on disk (docs/data/it-model-schema.md). Enum fields are nullable
    /// so that a missing value is reported by the validator instead of silently taking the first value.
    /// The fields that version 2 added are nullable too, so that a version 1 file using them is refused.
    /// </summary>
    public sealed class ItModelJson
    {
        public int SchemaVersion { get; set; }
        public string Description { get; set; }
        public List<SiteJson> Sites { get; set; } = new List<SiteJson>();
        public List<DeskJson> Desks { get; set; } = new List<DeskJson>();
        public List<VlanJson> Vlans { get; set; } = new List<VlanJson>();
        public List<DeviceJson> Devices { get; set; } = new List<DeviceJson>();
        public List<LinkJson> Links { get; set; } = new List<LinkJson>();
        public List<RouteJson> Routes { get; set; } = new List<RouteJson>();
        public List<InterSiteFlowJson> InterSiteFlows { get; set; } = new List<InterSiteFlowJson>();
        public List<HostGroupJson> HostGroups { get; set; } = new List<HostGroupJson>();
        public List<HostJson> Hosts { get; set; } = new List<HostJson>();
        public List<AccountJson> Accounts { get; set; } = new List<AccountJson>();
        public List<BackupJson> Backups { get; set; } = new List<BackupJson>();

        public sealed class SiteJson
        {
            public string Id { get; set; }
            public string NameKey { get; set; }
            public int? ActivityWeight { get; set; }
            public int? UtcOffsetHours { get; set; }
            public bool? Headquarters { get; set; }
            public bool? MarketCritical { get; set; }
        }

        public sealed class DeskJson
        {
            public string Id { get; set; }
            public string Site { get; set; }
            public string Zone { get; set; }
        }

        public sealed class VlanJson
        {
            public string Id { get; set; }
            public string Site { get; set; }
            public int Tag { get; set; }
            public string Subnet { get; set; }
            public VlanKind? Kind { get; set; }
        }

        public sealed class DeviceJson
        {
            public string Id { get; set; }
            public string Site { get; set; }
            public DeviceKind? Kind { get; set; }
            public List<string> Vlans { get; set; } = new List<string>();
        }

        public sealed class LinkJson
        {
            public string Id { get; set; }
            public LinkKind? Kind { get; set; }
            public string From { get; set; }
            public string To { get; set; }
        }

        public sealed class RouteJson
        {
            public string FromVlan { get; set; }
            public string ToVlan { get; set; }
            public string Via { get; set; }
            public List<string> Protocols { get; set; } = new List<string>();
        }

        public sealed class InterSiteFlowJson
        {
            public string FromVlan { get; set; }
            public string ToVlan { get; set; }
            public string Link { get; set; }
            public List<string> Protocols { get; set; } = new List<string>();
        }

        /// <summary>A batch of workstations sharing a site, a VLAN and a desk.</summary>
        public sealed class HostGroupJson
        {
            public string Id { get; set; }
            public string Site { get; set; }
            public string Vlan { get; set; }
            public string Desk { get; set; }
            public int Count { get; set; }
            public string NamePattern { get; set; }
            public int StartIndex { get; set; }
            public HostRole? Role { get; set; }
            public bool? Edr { get; set; }
            public bool? ItStaff { get; set; }
            public bool? StrongAuthentication { get; set; }
        }

        public sealed class HostJson
        {
            public string Id { get; set; }
            public string Site { get; set; }
            public string Vlan { get; set; }
            public string Desk { get; set; }
            public HostRole? Role { get; set; }
            public List<string> ReachFromVlans { get; set; } = new List<string>();
            public bool? Edr { get; set; }
        }

        public sealed class AccountJson
        {
            public string Id { get; set; }
            public AccountKind? Kind { get; set; }
            public AccountPrivilege? Privilege { get; set; }
            public List<string> Hosts { get; set; } = new List<string>();
            public bool? StrongAuthentication { get; set; }
        }

        public sealed class BackupJson
        {
            public string Id { get; set; }
            public BackupKind? Kind { get; set; }
            public string Host { get; set; }
            public List<string> Covers { get; set; } = new List<string>();
        }
    }
}
