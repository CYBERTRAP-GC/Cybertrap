using System;
using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Randomness;

namespace Cybertrap.Core.State
{
    /// <summary>
    /// The one place that knows what a running game is made of: the clock, the random generator, the
    /// command journal and the parts that each system adds. It takes snapshots and puts them back.
    /// Both happen between two frames of the loop, when no command and no event is waiting.
    /// </summary>
    public sealed class GameState
    {
        private readonly GameClock _clock;
        private readonly SimRandom _random;
        private readonly CommandBus _commands;
        private readonly EventBus _events;
        private readonly List<StatePart> _parts = new List<StatePart>();
        private ulong _seed;

        /// <param name="random">Not drawn from yet: its state is taken as the seed of the game.</param>
        public GameState(GameClock clock, SimRandom random, CommandBus commands, EventBus events)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _seed = random.State;
        }

        public IReadOnlyList<StatePart> Parts => _parts;

        public void Add(StatePart part)
        {
            if (part == null)
            {
                throw new ArgumentNullException(nameof(part));
            }

            if (IndexOf(part.Key) >= 0)
            {
                throw new ArgumentException($"state part '{part.Key}' is already there", nameof(part));
            }

            _parts.Add(part);
        }

        public GameSnapshot Capture()
        {
            if (_commands.PendingCount > 0 || _events.PendingCount > 0)
            {
                throw new InvalidOperationException("A snapshot is taken between frames, with nothing waiting.");
            }

            var parts = new List<PartSnapshot>(_parts.Count);
            foreach (StatePart part in _parts)
            {
                parts.Add(new PartSnapshot(part.Key, part.Capture()));
            }

            return new GameSnapshot(
                _seed, _clock.Capture(), _random.State, _commands.NextSequence,
                new List<CommandRecord>(_commands.Journal), parts);
        }

        /// <summary>
        /// Puts a snapshot back and forgets what was waiting. It throws ArgumentException on a snapshot
        /// of another game, and may then have restored some of it: the caller puts a good one back.
        /// </summary>
        public void Restore(GameSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            CheckParts(snapshot);
            _clock.Restore(snapshot.Clock);
            _commands.Restore(snapshot.Journal, snapshot.NextSequence);
            _events.DiscardPending();
            _random.Restore(snapshot.RandomState);
            _seed = snapshot.Seed;
            foreach (PartSnapshot part in snapshot.Parts)
            {
                _parts[IndexOf(part.Key)].Restore(part.State);
            }
        }

        // A save has exactly the parts of this game: one more or one less means another version of it.
        private void CheckParts(GameSnapshot snapshot)
        {
            var seen = new HashSet<string>();
            foreach (PartSnapshot part in snapshot.Parts)
            {
                if (IndexOf(part.Key) < 0 || !seen.Add(part.Key))
                {
                    throw new ArgumentException($"unexpected state part '{part.Key}'", nameof(snapshot));
                }
            }

            if (seen.Count != _parts.Count)
            {
                throw new ArgumentException("some state parts are missing", nameof(snapshot));
            }
        }

        private int IndexOf(string key)
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                if (_parts[i].Key == key)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
