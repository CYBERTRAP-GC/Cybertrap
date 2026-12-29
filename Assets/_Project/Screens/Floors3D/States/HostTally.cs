using System;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>How many of the hosts shown by one desk are in each state.</summary>
    public sealed class HostTally : IEquatable<HostTally>
    {
        /// <summary>From the state that matters most to the one that matters least. A tie goes to the first.</summary>
        public static readonly HostState[] MostSevereFirst =
        {
            HostState.Encrypted, HostState.Infected, HostState.Isolated, HostState.Suspect, HostState.Healthy,
        };

        private readonly int[] _counts = new int[MostSevereFirst.Length];

        public int Total { get; private set; }

        public int Of(HostState state) => _counts[(int)state];

        public void Add(HostState state)
        {
            _counts[(int)state]++;
            Total++;
        }

        public void Clear()
        {
            Array.Clear(_counts, 0, _counts.Length);
            Total = 0;
        }

        public void CopyFrom(HostTally other)
        {
            Array.Copy(other._counts, _counts, _counts.Length);
            Total = other.Total;
        }

        /// <summary>The state of most hosts: what the desk itself shows (decision D9). Healthy when empty.</summary>
        public HostState Dominant
        {
            get
            {
                var dominant = HostState.Healthy;
                var most = 0;
                foreach (var state in MostSevereFirst)
                {
                    if (Of(state) > most)
                    {
                        most = Of(state);
                        dominant = state;
                    }
                }

                return dominant;
            }
        }

        /// <summary>The most severe state present. Healthy when empty.</summary>
        public HostState Worst
        {
            get
            {
                foreach (var state in MostSevereFirst)
                {
                    if (Of(state) > 0)
                    {
                        return state;
                    }
                }

                return HostState.Healthy;
            }
        }

        /// <summary>True when the hosts are not all in the same state: the desk then shows their shares.</summary>
        public bool IsMixed => Total > 0 && Of(Dominant) < Total;

        public bool Equals(HostTally other)
        {
            if (other == null)
            {
                return false;
            }

            for (var i = 0; i < _counts.Length; i++)
            {
                if (_counts[i] != other._counts[i])
                {
                    return false;
                }
            }

            return true;
        }

        public override bool Equals(object obj) => Equals(obj as HostTally);

        public override int GetHashCode()
        {
            var hash = 0;
            foreach (var count in _counts)
            {
                hash = unchecked(hash * 31 + count);
            }

            return hash;
        }
    }
}
