using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Content.Schema
{
    /// <summary>
    /// Checks an IT model file before it is turned into a model: unique ids, references that resolve,
    /// values in range. It reports every problem it finds, each with the path of the faulty entry.
    /// </summary>
    public sealed partial class ItModelValidator
    {
        private readonly ItModelJson _model;
        private readonly List<string> _errors = new List<string>();

        private readonly IdIndex _sites = new IdIndex();
        private readonly IdIndex _desks = new IdIndex();
        private readonly IdIndex _vlans = new IdIndex();
        private readonly IdIndex _devices = new IdIndex();
        private readonly IdIndex _links = new IdIndex();
        private readonly IdIndex _groups = new IdIndex();
        private readonly IdIndex _hosts = new IdIndex();
        private readonly IdIndex _accounts = new IdIndex();

        // What we know about each registered entity, in the order of its index.
        private readonly List<int> _deskSite = new List<int>();
        private readonly List<int> _vlanSite = new List<int>();
        private readonly List<int> _deviceSite = new List<int>();
        private readonly List<DeviceKind?> _deviceKind = new List<DeviceKind?>();
        private readonly List<HashSet<int>> _deviceVlans = new List<HashSet<int>>();
        private readonly HashSet<int> _sitesWithVlan = new HashSet<int>();
        private readonly HashSet<string> _vlanTags = new HashSet<string>();

        private ItModelValidator(ItModelJson model)
        {
            _model = model;
        }

        public static IReadOnlyList<string> Validate(ItModelJson model)
        {
            return new ItModelValidator(model).Run();
        }

        private IReadOnlyList<string> Run()
        {
            CheckSchemaVersion();
            CheckSites();
            CheckDesks();
            CheckVlans();
            CheckDevices();
            CheckLinks();
            CheckRoutes();
            CheckHostGroups();
            CheckHosts();
            CheckAccounts();
            CheckEverySiteHasAVlan();
            CheckVersionRules();
            return _errors;
        }

        private void CheckSchemaVersion()
        {
            if (_model.SchemaVersion < ItModelConstants.FirstSchemaVersion
                || _model.SchemaVersion > ItModelConstants.LatestSchemaVersion)
            {
                Add("schemaVersion",
                    $"{_model.SchemaVersion} is not supported, expected {ItModelConstants.FirstSchemaVersion}"
                    + $" to {ItModelConstants.LatestSchemaVersion}");
            }
        }

        private void CheckSites()
        {
            for (int i = 0; i < _model.Sites.Count; i++)
            {
                string path = At("sites", i);
                RequireText(path + ".nameKey", _model.Sites[i].NameKey);
                Register(_sites, path, _model.Sites[i].Id);
            }
        }

        private void CheckDesks()
        {
            for (int i = 0; i < _model.Desks.Count; i++)
            {
                ItModelJson.DeskJson desk = _model.Desks[i];
                string path = At("desks", i);
                int index = Register(_desks, path, desk.Id);
                int site = Resolve(_sites, path + ".site", desk.Site, "site");
                RequireText(path + ".zone", desk.Zone);
                if (index >= 0)
                {
                    _deskSite.Add(site);
                }
            }
        }

        private void CheckVlans()
        {
            for (int i = 0; i < _model.Vlans.Count; i++)
            {
                ItModelJson.VlanJson vlan = _model.Vlans[i];
                string path = At("vlans", i);
                int index = Register(_vlans, path, vlan.Id);
                int site = Resolve(_sites, path + ".site", vlan.Site, "site");
                RequireValue(path + ".kind", vlan.Kind.HasValue);
                CheckTag(path, vlan.Tag, site);
                if (!Ipv4Cidr.IsValid(vlan.Subnet))
                {
                    Add(path + ".subnet", $"'{vlan.Subnet}' is not an IPv4 network such as 10.0.0.0/24");
                }

                if (index >= 0)
                {
                    _vlanSite.Add(site);
                }

                if (site >= 0)
                {
                    _sitesWithVlan.Add(site);
                }
            }
        }

        private void CheckTag(string path, int tag, int site)
        {
            if (tag < ItModelConstants.MinVlanTag || tag > ItModelConstants.MaxVlanTag)
            {
                Add(path + ".tag",
                    $"{tag} is outside {ItModelConstants.MinVlanTag} to {ItModelConstants.MaxVlanTag}");
            }
            else if (site >= 0 && !_vlanTags.Add(site + ":" + tag))
            {
                Add(path + ".tag", $"tag {tag} is already used in site '{_sites.IdAt(site)}'");
            }
        }

        private void CheckDevices()
        {
            for (int i = 0; i < _model.Devices.Count; i++)
            {
                ItModelJson.DeviceJson device = _model.Devices[i];
                string path = At("devices", i);
                int index = Register(_devices, path, device.Id);
                int site = Resolve(_sites, path + ".site", device.Site, "site");
                RequireValue(path + ".kind", device.Kind.HasValue);
                HashSet<int> attached = CheckAttachedVlans(path, device, site);
                if (index >= 0)
                {
                    _deviceSite.Add(site);
                    _deviceKind.Add(device.Kind);
                    _deviceVlans.Add(attached);
                }
            }
        }

        private HashSet<int> CheckAttachedVlans(string path, ItModelJson.DeviceJson device, int site)
        {
            var attached = new HashSet<int>();
            for (int j = 0; j < device.Vlans.Count; j++)
            {
                string vlanPath = At(path + ".vlans", j);
                int vlan = Resolve(_vlans, vlanPath, device.Vlans[j], "VLAN");
                if (vlan < 0)
                {
                    continue;
                }

                CheckSameSite(vlanPath, "VLAN", _vlans.IdAt(vlan), _vlanSite[vlan], site);
                attached.Add(vlan);
            }

            return attached;
        }

        private void CheckLinks()
        {
            for (int i = 0; i < _model.Links.Count; i++)
            {
                ItModelJson.LinkJson link = _model.Links[i];
                string path = At("links", i);
                Register(_links, path, link.Id);
                RequireValue(path + ".kind", link.Kind.HasValue);
                int from = Resolve(_devices, path + ".from", link.From, "device");
                int to = Resolve(_devices, path + ".to", link.To, "device");
                if (from >= 0 && to >= 0)
                {
                    CheckLinkEnds(path, link.Kind, from, to);
                }
            }
        }

        private void CheckLinkEnds(string path, LinkKind? kind, int from, int to)
        {
            if (from == to)
            {
                Add(path, "a link must join two different devices");
                return;
            }

            bool knownSites = _deviceSite[from] >= 0 && _deviceSite[to] >= 0;
            bool sameSite = _deviceSite[from] == _deviceSite[to];
            if (kind == LinkKind.Lan && knownSites && !sameSite)
            {
                Add(path, "a LAN link must stay inside one site");
            }

            if (kind == LinkKind.Vpn && knownSites && sameSite)
            {
                Add(path, "a VPN link must join two different sites");
            }

            if (kind == LinkKind.Vpn && !(IsGateway(from) && IsGateway(to)))
            {
                Add(path, "a VPN link must join two VPN gateways");
            }
        }

        private bool IsGateway(int device)
        {
            return _deviceKind[device] == DeviceKind.VpnGateway;
        }

        private void CheckRoutes()
        {
            for (int i = 0; i < _model.Routes.Count; i++)
            {
                ItModelJson.RouteJson route = _model.Routes[i];
                string path = At("routes", i);
                int from = Resolve(_vlans, path + ".fromVlan", route.FromVlan, "VLAN");
                int to = Resolve(_vlans, path + ".toVlan", route.ToVlan, "VLAN");
                int via = Resolve(_devices, path + ".via", route.Via, "device");
                if (from >= 0 && from == to)
                {
                    Add(path, "fromVlan and toVlan must be different");
                }

                CheckAttached(path + ".via", via, from);
                CheckAttached(path + ".via", via, to);
            }
        }

        private void CheckAttached(string path, int device, int vlan)
        {
            if (device >= 0 && vlan >= 0 && !_deviceVlans[device].Contains(vlan))
            {
                Add(path, $"device '{_devices.IdAt(device)}' is not attached to VLAN '{_vlans.IdAt(vlan)}'");
            }
        }

        private void CheckHostGroups()
        {
            for (int i = 0; i < _model.HostGroups.Count; i++)
            {
                ItModelJson.HostGroupJson group = _model.HostGroups[i];
                string path = At("hostGroups", i);
                Register(_groups, path, group.Id);
                CheckPlacement(path, group.Site, group.Vlan, group.Desk);
                if (group.Count < 1 || group.StartIndex < 0)
                {
                    Add(path, "count must be at least 1 and startIndex at least 0");
                    continue;
                }

                CheckGroupNames(path, group);
            }
        }

        private void CheckGroupNames(string path, ItModelJson.HostGroupJson group)
        {
            List<string> names;
            try
            {
                names = HostGroupExpander.ExpandNames(group);
            }
            catch (Exception exception) when (exception is FormatException || exception is ArgumentNullException)
            {
                Add(path + ".namePattern", $"'{group.NamePattern}' is not a valid pattern: {exception.Message}");
                return;
            }

            foreach (string name in names)
            {
                if (!_hosts.TryAdd(name, out _))
                {
                    Add(path + ".namePattern", $"duplicate host name '{name}'");
                    return;
                }
            }
        }

        private void CheckHosts()
        {
            for (int i = 0; i < _model.Hosts.Count; i++)
            {
                ItModelJson.HostJson host = _model.Hosts[i];
                string path = At("hosts", i);
                Register(_hosts, path, host.Id);
                CheckPlacement(path, host.Site, host.Vlan, host.Desk);
                RequireValue(path + ".role", host.Role.HasValue);
                for (int j = 0; j < host.ReachFromVlans.Count; j++)
                {
                    Resolve(_vlans, At(path + ".reachFromVlans", j), host.ReachFromVlans[j], "VLAN");
                }
            }
        }

        // A host, or a group of hosts, sits in a VLAN and at a desk that both belong to its site.
        private void CheckPlacement(string path, string siteId, string vlanId, string deskId)
        {
            int site = Resolve(_sites, path + ".site", siteId, "site");
            int vlan = Resolve(_vlans, path + ".vlan", vlanId, "VLAN");
            int desk = Resolve(_desks, path + ".desk", deskId, "desk");
            if (vlan >= 0)
            {
                CheckSameSite(path + ".vlan", "VLAN", vlanId, _vlanSite[vlan], site);
            }

            if (desk >= 0)
            {
                CheckSameSite(path + ".desk", "desk", deskId, _deskSite[desk], site);
            }
        }

        private void CheckSameSite(string path, string what, string id, int entitySite, int expectedSite)
        {
            if (entitySite >= 0 && expectedSite >= 0 && entitySite != expectedSite)
            {
                Add(path, $"{what} '{id}' is not in site '{_sites.IdAt(expectedSite)}'");
            }
        }

        private void CheckAccounts()
        {
            for (int i = 0; i < _model.Accounts.Count; i++)
            {
                ItModelJson.AccountJson account = _model.Accounts[i];
                string path = At("accounts", i);
                Register(_accounts, path, account.Id);
                RequireValue(path + ".kind", account.Kind.HasValue);
                RequireValue(path + ".privilege", account.Privilege.HasValue);
                for (int j = 0; j < account.Hosts.Count; j++)
                {
                    Resolve(_hosts, At(path + ".hosts", j), account.Hosts[j], "host");
                }
            }
        }

        private void CheckEverySiteHasAVlan()
        {
            for (int site = 0; site < _sites.Count; site++)
            {
                if (!_sitesWithVlan.Contains(site))
                {
                    Add("sites", $"site '{_sites.IdAt(site)}' has no VLAN");
                }
            }
        }

        private void Add(string path, string message)
        {
            _errors.Add(path + ": " + message);
        }

        private static string At(string list, int position)
        {
            return list + "[" + position + "]";
        }

        private void RequireText(string path, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Add(path, "is required");
            }
        }

        private void RequireValue(string path, bool present)
        {
            if (!present)
            {
                Add(path, "is required");
            }
        }

        // Returns the index of a new id, or -1 when the id is missing or already taken.
        private int Register(IdIndex index, string path, string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                Add(path + ".id", "is required");
                return -1;
            }

            if (!index.TryAdd(id, out int added))
            {
                Add(path + ".id", $"duplicate id '{id}'");
                return -1;
            }

            return added;
        }

        // Returns the index an id points to, or -1 after reporting why it points nowhere.
        private int Resolve(IdIndex index, string path, string id, string what)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                Add(path, what + " is required");
                return -1;
            }

            if (!index.TryGetIndex(id, out int found))
            {
                Add(path, $"unknown {what} '{id}'");
                return -1;
            }

            return found;
        }
    }
}
