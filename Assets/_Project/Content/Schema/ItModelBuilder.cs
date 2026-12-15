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
        private readonly ItModelJson _json;
        private readonly IdIndex _sites;
        private readonly IdIndex _desks;
        private readonly IdIndex _vlans;
        private readonly IdIndex _devices;

        private ItModelBuilder(ItModelJson json)
        {
            _json = json;
            _sites = IndexOf(json.Sites.Select(site => site.Id));
            _desks = IndexOf(json.Desks.Select(desk => desk.Id));
            _vlans = IndexOf(json.Vlans.Select(vlan => vlan.Id));
            _devices = IndexOf(json.Devices.Select(device => device.Id));
        }

        public static ItModel Build(ItModelJson json)
        {
            return new ItModelBuilder(json).Build();
        }

        private ItModel Build()
        {
            List<Host> hosts = BuildHosts();
            return new ItModel(
                _json.SchemaVersion, BuildSites(), BuildDesks(), BuildVlans(), BuildNetwork(), hosts,
                BuildAccounts(IndexOf(hosts.Select(host => host.Id))));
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
            return _json.Sites.Select((site, i) => new Site(i, site.Id, site.NameKey)).ToList();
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
                    _vlans.IndexOf(route.FromVlan), _vlans.IndexOf(route.ToVlan), _devices.IndexOf(route.Via)))
                .ToList();
            return new NetworkTopology(devices, links, routes);
        }

        private List<Host> BuildHosts()
        {
            var hosts = new List<Host>();
            foreach (ItModelJson.HostJson host in _json.Hosts)
            {
                hosts.Add(NewHost(
                    hosts.Count, host.Id, host.Site, host.Vlan, host.Desk, host.Role.Value,
                    host.ReachFromVlans.Select(_vlans.IndexOf).ToList()));
            }

            foreach (ItModelJson.HostGroupJson group in _json.HostGroups)
            {
                HostRole role = group.Role ?? HostRole.Workstation;
                foreach (string name in HostGroupExpander.ExpandNames(group))
                {
                    hosts.Add(NewHost(hosts.Count, name, group.Site, group.Vlan, group.Desk, role, Array.Empty<int>()));
                }
            }

            return hosts;
        }

        private Host NewHost(
            int index, string id, string site, string vlan, string desk, HostRole role, IReadOnlyList<int> reach)
        {
            return new Host(index, id, _sites.IndexOf(site), _vlans.IndexOf(vlan), _desks.IndexOf(desk), role, reach);
        }

        private List<Account> BuildAccounts(IdIndex hostIds)
        {
            return _json.Accounts
                .Select((account, i) => new Account(
                    i, account.Id, account.Kind.Value, account.Privilege.Value,
                    account.Hosts.Select(hostIds.IndexOf).ToList()))
                .ToList();
        }
    }
}
