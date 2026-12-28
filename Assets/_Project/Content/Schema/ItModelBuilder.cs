using System;
using System.Collections.Generic;
using System.Linq;
using Cybertrap.Core.Model;

namespace Cybertrap.Content.Schema
{
    /// <summary>
    /// Turns an IT model file into the model. The file must have passed <see cref="ItModelValidator"/>:
    /// the builder trusts its references. Entities keep their order in the file, explicit hosts come
    /// before the hosts of the groups, so the same file always gives the same indexes.
    /// </summary>
    public sealed class ItModelBuilder
    {
        private const int NoHost = -1;

        private readonly ItModelJson _json;
        private readonly IdIndex _sites;
        private readonly IdIndex _desks;
        private readonly IdIndex _vlans;
        private readonly IdIndex _devices;
        private readonly IdIndex _links;

        private ItModelBuilder(ItModelJson json)
        {
            _json = json;
            _sites = IndexOf(json.Sites.Select(site => site.Id));
            _desks = IndexOf(json.Desks.Select(desk => desk.Id));
            _vlans = IndexOf(json.Vlans.Select(vlan => vlan.Id));
            _devices = IndexOf(json.Devices.Select(device => device.Id));
            _links = IndexOf(json.Links.Select(link => link.Id));
        }

        public static ItModel Build(ItModelJson json)
        {
            return new ItModelBuilder(json).Build();
        }

        private ItModel Build()
        {
            List<Host> hosts = BuildHosts();
            IdIndex hostIds = IndexOf(hosts.Select(host => host.Id));
            return new ItModel(
                _json.SchemaVersion, BuildSites(), BuildDesks(), BuildVlans(), BuildNetwork(), hosts,
                BuildAccounts(hostIds), BuildBackups(hostIds));
        }

        private static IdIndex IndexOf(IEnumerable<string> ids)
        {
            var index = new IdIndex();
            foreach (string id in ids)
            {
                index.Add(id);
            }

            return index;
        }

        private List<Site> BuildSites()
        {
            return _json.Sites
                .Select((site, i) => new Site(
                    i, site.Id, site.NameKey, site.ActivityWeight ?? ItModelConstants.DefaultActivityWeight,
                    site.UtcOffsetHours ?? 0, site.Headquarters ?? false, site.MarketCritical ?? false))
                .ToList();
        }

        private List<Desk> BuildDesks()
        {
            return _json.Desks.Select((desk, i) => new Desk(i, desk.Id, _sites.IndexOf(desk.Site), desk.Zone)).ToList();
        }

        private List<Vlan> BuildVlans()
        {
            return _json.Vlans
                .Select((vlan, i) => new Vlan(
                    i, vlan.Id, _sites.IndexOf(vlan.Site), vlan.Tag, vlan.Subnet, vlan.Kind.Value))
                .ToList();
        }

        private NetworkTopology BuildNetwork()
        {
            List<Device> devices = _json.Devices
                .Select((device, i) => new Device(
                    i, device.Id, _sites.IndexOf(device.Site), device.Kind.Value,
                    device.Vlans.Select(_vlans.IndexOf).ToList()))
                .ToList();
            List<NetworkLink> links = _json.Links
                .Select((link, i) => new NetworkLink(
                    i, link.Id, link.Kind.Value, _devices.IndexOf(link.From), _devices.IndexOf(link.To)))
                .ToList();
            List<Route> routes = _json.Routes
                .Select(route => new Route(
                    _vlans.IndexOf(route.FromVlan), _vlans.IndexOf(route.ToVlan), _devices.IndexOf(route.Via),
                    route.Protocols.ToList()))
                .ToList();
            List<InterSiteFlow> flows = _json.InterSiteFlows
                .Select(flow => new InterSiteFlow(
                    _vlans.IndexOf(flow.FromVlan), _vlans.IndexOf(flow.ToVlan), _links.IndexOf(flow.Link),
                    flow.Protocols.ToList()))
                .ToList();
            return new NetworkTopology(devices, links, routes, flows);
        }

        private List<Host> BuildHosts()
        {
            var hosts = new List<Host>();
            foreach (ItModelJson.HostJson host in _json.Hosts)
            {
                hosts.Add(new Host(
                    hosts.Count, host.Id, _sites.IndexOf(host.Site), _vlans.IndexOf(host.Vlan),
                    _desks.IndexOf(host.Desk), host.Role.Value,
                    host.ReachFromVlans.Select(_vlans.IndexOf).ToList(), host.Edr ?? false, false));
            }

            foreach (ItModelJson.HostGroupJson group in _json.HostGroups)
            {
                AddGroupHosts(hosts, group);
            }

            return hosts;
        }

        private void AddGroupHosts(List<Host> hosts, ItModelJson.HostGroupJson group)
        {
            HostRole role = group.Role ?? HostRole.Workstation;
            int site = _sites.IndexOf(group.Site);
            int vlan = _vlans.IndexOf(group.Vlan);
            int desk = _desks.IndexOf(group.Desk);
            foreach (string name in HostGroupExpander.ExpandNames(group))
            {
                hosts.Add(new Host(
                    hosts.Count, name, site, vlan, desk, role, Array.Empty<int>(), group.Edr ?? false,
                    group.ItStaff ?? false));
            }
        }

        private List<Account> BuildAccounts(IdIndex hostIds)
        {
            List<Account> accounts = _json.Accounts
                .Select((account, i) => new Account(
                    i, account.Id, account.Kind.Value, account.Privilege.Value,
                    account.Hosts.Select(hostIds.IndexOf).ToList(), account.StrongAuthentication ?? false))
                .ToList();

            // A version 1 file says nothing about ordinary users: its model stays as it was.
            if (_json.SchemaVersion >= ItModelConstants.LatestSchemaVersion)
            {
                OrdinaryAccounts.AddTo(accounts, _json.HostGroups, hostIds);
            }

            return accounts;
        }

        private List<Backup> BuildBackups(IdIndex hostIds)
        {
            return _json.Backups
                .Select((backup, i) => new Backup(
                    i, backup.Id, backup.Kind.Value,
                    string.IsNullOrWhiteSpace(backup.Host) ? NoHost : hostIds.IndexOf(backup.Host),
                    backup.Covers.Select(hostIds.IndexOf).ToList()))
                .ToList();
        }
    }
}
