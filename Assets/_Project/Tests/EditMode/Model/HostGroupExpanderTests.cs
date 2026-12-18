using System;
using Cybertrap.Content.Schema;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    public sealed class HostGroupExpanderTests
    {
        private static ItModelJson.HostGroupJson Group(string pattern, int count, int start)
        {
            return new ItModelJson.HostGroupJson { NamePattern = pattern, Count = count, StartIndex = start };
        }

        [Test]
        public void ExpandNames_PatternAndStart_FormatsEachNumber()
        {
            var names = HostGroupExpander.ExpandNames(Group("PAR-WS-{0:000}", 3, 8));

            Assert.That(names, Is.EqualTo(new[] { "PAR-WS-008", "PAR-WS-009", "PAR-WS-010" }));
        }

        [Test]
        public void ExpandNames_SameGroupTwice_GivesTheSameNames()
        {
            var group = Group("LON-WS-{0:000}", 50, 1);

            Assert.That(HostGroupExpander.ExpandNames(group), Is.EqualTo(HostGroupExpander.ExpandNames(group)));
        }

        [Test]
        public void ExpandNames_InvalidPattern_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => HostGroupExpander.ExpandNames(Group("PAR-WS-{", 2, 1)));
        }

        [Test]
        public void ExpandNames_ZeroCount_GivesNoName()
        {
            Assert.That(HostGroupExpander.ExpandNames(Group("PAR-WS-{0}", 0, 1)), Is.Empty);
        }
    }
}
