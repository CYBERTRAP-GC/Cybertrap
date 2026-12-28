using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;

namespace Cybertrap.Core.State
{
    /// <summary>
    /// A game at one moment: everything that changes while playing. The data files are not in it, a
    /// snapshot is taken back by a game built from the same ones. It is what a save writes and what a
    /// player who joins receives. The seed and the journal are enough to play the game again from the
    /// start, which is what the debrief needs.
    /// </summary>
    public sealed class GameSnapshot
    {
        public GameSnapshot(
            ulong seed, ClockState clock, ulong randomState, long nextSequence, IReadOnlyList<CommandRecord> journal,
            IReadOnlyList<PartSnapshot> parts)
        {
            Seed = seed;
            Clock = clock;
            RandomState = randomState;
            NextSequence = nextSequence;
            Journal = journal;
            Parts = parts;
        }

        public ulong Seed { get; }

        public ClockState Clock { get; }

        public ulong RandomState { get; }

        /// <summary>The number the next accepted command gets.</summary>
        public long NextSequence { get; }

        public IReadOnlyList<CommandRecord> Journal { get; }

        public IReadOnlyList<PartSnapshot> Parts { get; }
    }
}
