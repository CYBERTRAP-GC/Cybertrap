using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Content.Schema
{
    /// <summary>
    /// Makes the accounts of ordinary users, which a file does not list: one standard account per
    /// workstation of the host groups, used on that host only. There is no randomness.
    /// </summary>
    public static class OrdinaryAccounts
    {
        /// <summary>Adds them after the accounts already there, in the order of the groups.</summary>
        public static void AddTo(
            List<Account> accounts, IEnumerable<ItModelJson.HostGroupJson> groups, IdIndex hostIds)
        {
            foreach (ItModelJson.HostGroupJson group in groups)
            {
                if ((group.Role ?? HostRole.Workstation) != HostRole.Workstation)
                {
                    continue;
                }

                foreach (string host in HostGroupExpander.ExpandNames(group))
                {
                    accounts.Add(new Account(
                        accounts.Count, ItModelConstants.GeneratedAccountIdPrefix + host, AccountKind.User,
                        AccountPrivilege.Standard, new[] { hostIds.IndexOf(host) },
                        group.StrongAuthentication ?? false));
                }
            }
        }
    }
}
