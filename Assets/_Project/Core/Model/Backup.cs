using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    /// <summary>A way of saving servers. Whether its copies are still sound is game state, not model.</summary>
    public sealed class Backup
    {
        public Backup(int index, string id, BackupKind kind, int hostIndex, IReadOnlyList<int> coveredHostIndexes)
        {
            Index = index;
            Id = id;
            Kind = kind;
            HostIndex = hostIndex;
            CoveredHostIndexes = coveredHostIndexes;
        }

        public int Index { get; }
        public string Id { get; }
        public BackupKind Kind { get; }

        /// <summary>The server that holds the copies, or -1 when they are on no host of the model.</summary>
        public int HostIndex { get; }

        public IReadOnlyList<int> CoveredHostIndexes { get; }
    }
}
