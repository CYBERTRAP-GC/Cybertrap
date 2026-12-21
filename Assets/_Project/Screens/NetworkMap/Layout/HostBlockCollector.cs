using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Sorts the hosts of the model into the blocks the map draws: the workstations of one desk in one
    /// VLAN make one block, every other host is a block of its own. Blocks keep the order in which
    /// their first host appears in the model, so the same file always gives the same map.
    /// </summary>
    internal static class HostBlockCollector
    {
        private sealed class Draft
        {
            public Draft(HostBlockKind kind, Host first)
            {
                Kind = kind;
                First = first;
                Count = 1;
            }

            public HostBlockKind Kind { get; }
            public Host First { get; }
            public int Count { get; set; }
        }

        /// <summary>The blocks of each VLAN, indexed by VLAN index. Their bounds are not set yet.</summary>
        public static List<HostBlock>[] CollectByVlan(ItModel model)
        {
            List<Draft>[] drafts = NewLists<Draft>(model.Vlans.Count);
            var groups = new Dictionary<(int Vlan, int Desk), Draft>();
            for (int i = 0; i < model.Hosts.Count; i++)
            {
                Add(model.Hosts[i], drafts, groups);
            }

            return ToBlocks(drafts);
        }

        private static void Add(Host host, List<Draft>[] drafts, Dictionary<(int Vlan, int Desk), Draft> groups)
        {
            if (host.Role != HostRole.Workstation)
            {
                drafts[host.VlanIndex].Add(new Draft(HostBlockKind.SingleHost, host));
                return;
            }

            var key = (host.VlanIndex, host.DeskIndex);
            if (groups.TryGetValue(key, out Draft group))
            {
                group.Count++;
                return;
            }

            group = new Draft(HostBlockKind.WorkstationGroup, host);
            groups.Add(key, group);
            drafts[host.VlanIndex].Add(group);
        }

        private static List<HostBlock>[] ToBlocks(List<Draft>[] drafts)
        {
            List<HostBlock>[] blocks = NewLists<HostBlock>(drafts.Length);
            for (int vlan = 0; vlan < drafts.Length; vlan++)
            {
                foreach (Draft draft in drafts[vlan])
                {
                    blocks[vlan].Add(new HostBlock(
                        draft.Kind, vlan, draft.First.DeskIndex, draft.First.Index, draft.Count, default));
                }
            }

            return blocks;
        }

        private static List<T>[] NewLists<T>(int count)
        {
            var lists = new List<T>[count];
            for (int i = 0; i < count; i++)
            {
                lists[i] = new List<T>();
            }

            return lists;
        }
    }
}
