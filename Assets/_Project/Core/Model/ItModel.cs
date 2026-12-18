using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    /// <summary>
    /// The static description of the company IT system, as loaded from the data files. It never
    /// changes during a game: the state of each host lives elsewhere. Every reference between
    /// entities is an index into the matching list.
    /// </summary>
    public sealed class ItModel
    {
        public ItModel(
            int schemaVersion, IReadOnlyList<Site> sites, IReadOnlyList<Desk> desks, IReadOnlyList<Vlan> vlans,
            NetworkTopology network, IReadOnlyList<Host> hosts, IReadOnlyList<Account> accounts)
        {
            SchemaVersion = schemaVersion;
            Sites = sites;
            Desks = desks;
            Vlans = vlans;
            Network = network;
            Hosts = hosts;
            Accounts = accounts;
            SiteIds = Index(sites, site => site.Id);
            VlanIds = Index(vlans, vlan => vlan.Id);
            HostIds = Index(hosts, host => host.Id);
        }

        public int SchemaVersion { get; }
        public IReadOnlyList<Site> Sites { get; }
        public IReadOnlyList<Desk> Desks { get; }
        public IReadOnlyList<Vlan> Vlans { get; }
        public NetworkTopology Network { get; }
        public IReadOnlyList<Host> Hosts { get; }
        public IReadOnlyList<Account> Accounts { get; }

        public IdIndex SiteIds { get; }
        public IdIndex VlanIds { get; }
        public IdIndex HostIds { get; }

        private static IdIndex Index<T>(IReadOnlyList<T> items, Func<T, string> idOf)
        {
            var index = new IdIndex();
            for (int i = 0; i < items.Count; i++)
            {
                index.Add(idOf(items[i]));
            }

            return index;
        }
    }
}
