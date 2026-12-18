using System;

namespace Cybertrap.Core.Randomness
{
    /// <summary>
    /// The only source of randomness of the simulation: same seed, same sequence, on every machine.
    /// It is SplitMix64, chosen because its whole state is one number: it is saved with a snapshot
    /// and put back exactly (<see cref="State"/>). Changing the algorithm would change what every saved
    /// seed produces, so it is a decision with a record, not a refactoring.
    /// Not thread-safe, and never to be replaced by System.Random or UnityEngine.Random in the simulation.
    /// </summary>
    public sealed class SimRandom
    {
        private const ulong Increment = 0x9E3779B97F4A7C15UL;
        private const ulong MixMultiplierA = 0xBF58476D1CE4E5B9UL;
        private const ulong MixMultiplierB = 0x94D049BB133111EBUL;
        private const int MixShiftA = 30;
        private const int MixShiftB = 27;
        private const int MixShiftC = 31;

        // A double has 53 bits of mantissa: keeping 53 random bits gives an even spread in [0, 1).
        private const int DoubleBits = 53;
        private const double DoubleScale = 1.0 / (1L << DoubleBits);

        public SimRandom(ulong seed)
        {
            State = seed;
        }

        /// <summary>The whole generator. Save it, and pass it to <see cref="Restore"/> to continue the same sequence.</summary>
        public ulong State { get; private set; }

        public void Restore(ulong state)
        {
            State = state;
        }

        public ulong NextUInt64()
        {
            unchecked
            {
                State += Increment;
                ulong z = State;
                z = (z ^ (z >> MixShiftA)) * MixMultiplierA;
                z = (z ^ (z >> MixShiftB)) * MixMultiplierB;
                return z ^ (z >> MixShiftC);
            }
        }

        /// <summary>A number from 0 up to, not including, <paramref name="maxExclusive"/>, with no bias toward small values.</summary>
        public int NextInt(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "must be greater than 0");
            }

            ulong bound = (ulong)maxExclusive;
            // Throw away the draws below 2^64 mod bound, so every remainder has the same number of sources.
            ulong threshold = unchecked(0UL - bound) % bound;
            ulong draw;
            do
            {
                draw = NextUInt64();
            }
            while (draw < threshold);

            return (int)(draw % bound);
        }

        /// <summary>A number from <paramref name="minInclusive"/> up to, not including, <paramref name="maxExclusive"/>.</summary>
        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "must be greater than the minimum");
            }

            return minInclusive + NextInt(maxExclusive - minInclusive);
        }

        /// <summary>A number from 0 up to, not including, 1.</summary>
        public double NextDouble()
        {
            return (NextUInt64() >> (64 - DoubleBits)) * DoubleScale;
        }

        /// <summary>True with the given probability, from 0 (never) to 1 (always). It always uses exactly one draw, so the sequence does not depend on the probability.</summary>
        public bool Chance(double probability)
        {
            if (!(probability >= 0 && probability <= 1))
            {
                throw new ArgumentOutOfRangeException(nameof(probability), probability, "must be between 0 and 1");
            }

            return NextDouble() < probability;
        }
    }
}
