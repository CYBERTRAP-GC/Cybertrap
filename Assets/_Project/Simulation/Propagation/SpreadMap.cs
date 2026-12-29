using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;

namespace Cybertrap.Simulation.Propagation
{
    /// <summary>
    /// What the IT model says about where the attack can go, worked out once: the ways into each VLAN
    /// and the links between each pair of sites. A source VLAN counts once however many flows link them.
    /// </summary>
    internal sealed class SpreadMap
    {
        private readonly List<Inflow>[] _inflows;
        private readonly Dictionary<(int, int), List<int>> _siteLinks = new Dictionary<(int, int), List<int>>();

        public SpreadMap(ItModel model, SpreadRates rates)
        {
            _inflows = new List<Inflow>[model.Vlans.Count];
            for (int vlan = 0; vlan < _inflows.Length; vlan++)
            {
                _inflows[vlan] = new List<Inflow> { new Inflow(vlan, rates.SameVlan, null) };
            }

            AddRoutes(model.Network.Routes, rates.AllowedFlow);
            AddInterSiteFlows(model.Network.InterSiteFlows, rates.InterSiteFlow);
            AddSiteLinks(model.Network);
        }

        public IReadOnlyList<Inflow> InflowsOf(int vlan)
        {
            return _inflows[vlan];
        }

        /// <summary>A domain controller deploys on its own site and on the sites a working link joins to it.</summary>
        public bool Reaches(int fromSite, int toSite, LinkStates states)
        {
            if (fromSite == toSite)
            {
                return true;
            }

            return _siteLinks.TryGetValue((fromSite, toSite), out List<int> links) && states.AnyOpen(links);
        }

        private void AddRoutes(IReadOnlyList<Route> routes, double rate)
        {
            var seen = new HashSet<(int, int)>();
            foreach (Route route in routes)
            {
                if (route.FromVlan != route.ToVlan && seen.Add((route.FromVlan, route.ToVlan)))
                {
                    _inflows[route.ToVlan].Add(new Inflow(route.FromVlan, rate, null));
                }
            }
        }

        private void AddInterSiteFlows(IReadOnlyList<InterSiteFlow> flows, double rate)
        {
            var links = new Dictionary<(int, int), List<int>>();
            foreach (InterSiteFlow flow in flows)
            {
                if (!links.TryGetValue((flow.FromVlan, flow.ToVlan), out List<int> carriers))
                {
                    carriers = new List<int>();
                    links.Add((flow.FromVlan, flow.ToVlan), carriers);
                    _inflows[flow.ToVlan].Add(new Inflow(flow.FromVlan, rate, carriers));
                }

                carriers.Add(flow.LinkIndex);
            }
        }

        private void AddSiteLinks(NetworkTopology network)
        {
            foreach (NetworkLink link in network.Links)
            {
                int a = network.Devices[link.DeviceA].SiteIndex;
                int b = network.Devices[link.DeviceB].SiteIndex;
                if (a != b)
                {
                    AddSiteLink(a, b, link.Index);
                    AddSiteLink(b, a, link.Index);
                }
            }
        }

        private void AddSiteLink(int from, int to, int link)
        {
            if (!_siteLinks.TryGetValue((from, to), out List<int> links))
            {
                links = new List<int>();
                _siteLinks.Add((from, to), links);
            }

            links.Add(link);
        }
    }
}
