using System;
using System.Collections.Generic;
using Cybertrap.Core.Randomness;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Randomness
{
    public sealed class SimRandomTests
    {
        private const ulong Seed = 20261218;

        [Test]
        public void NextUInt64_SeedZero_MatchesTheSplitMix64ReferenceValues()
        {
            var random = new SimRandom(0);

            Assert.That(random.NextUInt64(), Is.EqualTo(0xE220A8397B1DCDAFUL));
            Assert.That(random.NextUInt64(), Is.EqualTo(0x6E789E6AA1B965F4UL));
            Assert.That(random.NextUInt64(), Is.EqualTo(0x06C45D188009454FUL));
        }

        [Test]
        public void SameSeed_GivesTheSameSequence()
        {
            var first = new SimRandom(Seed);
            var second = new SimRandom(Seed);

            for (int i = 0; i < 100; i++)
            {
                Assert.That(second.NextUInt64(), Is.EqualTo(first.NextUInt64()));
            }
        }

        [Test]
        public void DifferentSeeds_GiveDifferentSequences()
        {
            var first = new SimRandom(Seed);
            var second = new SimRandom(Seed + 1);

            Assert.That(second.NextUInt64(), Is.Not.EqualTo(first.NextUInt64()));
        }

        [Test]
        public void Restore_SavedState_ContinuesTheSameSequence()
        {
            var original = new SimRandom(Seed);
            for (int i = 0; i < 10; i++)
            {
                original.NextUInt64();
            }

            var copy = new SimRandom(0);
            copy.Restore(original.State);

            for (int i = 0; i < 10; i++)
            {
                Assert.That(copy.NextInt(1000), Is.EqualTo(original.NextInt(1000)));
            }
        }

        [Test]
        public void NextInt_Bound_StaysInRangeAndReachesEveryValue()
        {
            var random = new SimRandom(Seed);
            var seen = new HashSet<int>();

            for (int i = 0; i < 1000; i++)
            {
                int value = random.NextInt(6);
                Assert.That(value, Is.InRange(0, 5));
                seen.Add(value);
            }

            Assert.That(seen, Has.Count.EqualTo(6));
        }

        [Test]
        public void NextInt_BoundOfOne_AlwaysZero()
        {
            var random = new SimRandom(Seed);

            for (int i = 0; i < 20; i++)
            {
                Assert.That(random.NextInt(1), Is.EqualTo(0));
            }
        }

        [Test]
        public void NextInt_LargeBound_StaysInRange()
        {
            var random = new SimRandom(Seed);

            for (int i = 0; i < 100; i++)
            {
                Assert.That(random.NextInt(int.MaxValue), Is.InRange(0, int.MaxValue - 1));
            }
        }

        [Test]
        public void NextInt_ManyDraws_SpreadsEvenly()
        {
            var random = new SimRandom(Seed);
            const int buckets = 10;
            const int draws = 100000;
            var counts = new int[buckets];

            for (int i = 0; i < draws; i++)
            {
                counts[random.NextInt(buckets)]++;
            }

            foreach (int count in counts)
            {
                Assert.That(count, Is.InRange(draws / buckets * 0.95, draws / buckets * 1.05));
            }
        }

        [Test]
        public void NextInt_WithMinimum_StaysInRange()
        {
            var random = new SimRandom(Seed);

            for (int i = 0; i < 200; i++)
            {
                Assert.That(random.NextInt(-3, 4), Is.InRange(-3, 3));
            }
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void NextInt_NonPositiveBound_Throws(int bound)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SimRandom(Seed).NextInt(bound));
        }

        [Test]
        public void NextInt_EmptyRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SimRandom(Seed).NextInt(5, 5));
        }

        [Test]
        public void NextDouble_ManyDraws_StaysInZeroToOneAndAveragesAboutHalf()
        {
            var random = new SimRandom(Seed);
            double sum = 0;
            const int draws = 100000;

            for (int i = 0; i < draws; i++)
            {
                double value = random.NextDouble();
                Assert.That(value, Is.GreaterThanOrEqualTo(0).And.LessThan(1));
                sum += value;
            }

            Assert.That(sum / draws, Is.EqualTo(0.5).Within(0.01));
        }

        [Test]
        public void Chance_ZeroAndOne_AreNeverAndAlways()
        {
            var random = new SimRandom(Seed);

            for (int i = 0; i < 100; i++)
            {
                Assert.That(random.Chance(0), Is.False);
                Assert.That(random.Chance(1), Is.True);
            }
        }

        [Test]
        public void Chance_Half_HappensAboutHalfTheTime()
        {
            var random = new SimRandom(Seed);
            int hits = 0;
            const int draws = 100000;

            for (int i = 0; i < draws; i++)
            {
                if (random.Chance(0.5))
                {
                    hits++;
                }
            }

            Assert.That(hits / (double)draws, Is.EqualTo(0.5).Within(0.01));
        }

        [Test]
        public void Chance_UsesOneDrawWhateverTheProbability()
        {
            var low = new SimRandom(Seed);
            var high = new SimRandom(Seed);

            low.Chance(0.01);
            high.Chance(0.99);

            Assert.That(low.State, Is.EqualTo(high.State));
        }

        [TestCase(-0.1)]
        [TestCase(1.1)]
        [TestCase(double.NaN)]
        public void Chance_InvalidProbability_Throws(double probability)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SimRandom(Seed).Chance(probability));
        }
    }
}
