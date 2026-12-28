using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    public sealed class Account
    {
        public Account(
            int index, string id, AccountKind kind, AccountPrivilege privilege, IReadOnlyList<int> hostIndexes,
            bool hasStrongAuthentication)
        {
            Index = index;
            Id = id;
            Kind = kind;
            Privilege = privilege;
            HostIndexes = hostIndexes;
            HasStrongAuthentication = hasStrongAuthentication;
        }

        public int Index { get; }
        public string Id { get; }
        public AccountKind Kind { get; }
        public AccountPrivilege Privilege { get; }

        /// <summary>The hosts where this account is used.</summary>
        public IReadOnlyList<int> HostIndexes { get; }

        /// <summary>A stolen password is not enough to come back with this account.</summary>
        public bool HasStrongAuthentication { get; }
    }
}
