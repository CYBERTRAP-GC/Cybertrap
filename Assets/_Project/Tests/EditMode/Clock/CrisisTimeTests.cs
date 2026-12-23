using System;
using Cybertrap.Core.Clock;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Clock
{
    public sealed class CrisisTimeTests
    {
        [TestCase(0, 1, "00:00:00")]
        [TestCase(1268, 1, "00:21:08")]
        [TestCase(7322, 2, "01:01:01")]
        [TestCase(90061, 1, "25:01:01")]
        public void Format_Step_WritesHoursMinutesSeconds(long step, int stepsPerGameSecond, string expected)
        {
            Assert.That(CrisisTime.Format(step, stepsPerGameSecond), Is.EqualTo(expected));
        }

        [Test]
        public void Format_NoStepsPerSecond_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CrisisTime.Format(1, 0));
        }
    }
}
