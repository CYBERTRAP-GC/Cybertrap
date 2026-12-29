using Cybertrap.Core.Model;
using Cybertrap.Screens.Floors3D;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class HostTallyTests
    {
        private static HostTally Tally(int healthy, int suspect = 0, int infected = 0, int encrypted = 0,
            int isolated = 0)
        {
            var tally = new HostTally();
            var counts = new[] { healthy, suspect, infected, encrypted, isolated };
            for (var state = 0; state < counts.Length; state++)
            {
                for (var i = 0; i < counts[state]; i++)
                {
                    tally.Add((HostState)state);
                }
            }

            return tally;
        }

        [Test]
        public void Dominant_IsTheStateOfMostHosts_WorstTheMostSevere()
        {
            var tally = Tally(healthy: 80, infected: 1);

            Assert.That(tally.Dominant, Is.EqualTo(HostState.Healthy));
            Assert.That(tally.Worst, Is.EqualTo(HostState.Infected));
            Assert.That(tally.IsMixed, Is.True);
        }

        [Test]
        public void Dominant_Tie_GoesToTheMoreSevereState()
        {
            Assert.That(Tally(healthy: 2, suspect: 2).Dominant, Is.EqualTo(HostState.Suspect));
            Assert.That(Tally(healthy: 0, infected: 3, isolated: 3).Dominant, Is.EqualTo(HostState.Infected));
            Assert.That(Tally(healthy: 0, infected: 3, encrypted: 3).Dominant, Is.EqualTo(HostState.Encrypted));
        }

        [Test]
        public void IsMixed_OneStateOrNoHost_IsFalse()
        {
            Assert.That(Tally(healthy: 0, encrypted: 84).IsMixed, Is.False);
            Assert.That(Tally(healthy: 0).IsMixed, Is.False);
            Assert.That(Tally(healthy: 0).Dominant, Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void ShareCode_LengthsFollowTheShares_AndAddUpToTheBar()
        {
            var code = ShareCode.Encode(Tally(healthy: 50, infected: 25, encrypted: 25), 4);

            var sum = 0;
            foreach (var state in HostTally.MostSevereFirst)
            {
                sum += ShareCode.Decode(code, state);
            }

            Assert.That(sum, Is.EqualTo(ShareCode.Units));
            Assert.That(ShareCode.Decode(code, HostState.Infected), Is.EqualTo(16));
            Assert.That(ShareCode.Decode(code, HostState.Encrypted), Is.EqualTo(16));
            Assert.That(ShareCode.Decode(code, HostState.Healthy), Is.EqualTo(31));
            Assert.That(ShareCode.Decode(code, HostState.Suspect), Is.Zero);
        }

        [Test]
        public void ShareCode_OneHostAmongHundreds_KeepsAVisibleSegment()
        {
            var code = ShareCode.Encode(Tally(healthy: 499, suspect: 1), 4);

            Assert.That(ShareCode.Decode(code, HostState.Suspect), Is.EqualTo(4));
            Assert.That(ShareCode.Decode(code, HostState.Healthy), Is.EqualTo(ShareCode.Units - 4));
        }
    }
}
