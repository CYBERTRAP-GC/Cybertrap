using System;
using Cybertrap.Screens.Floors3D;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class CrisisBlendTests
    {
        private const float Duration = 1.5f;
        private const float Tolerance = 1e-5f;

        [Test]
        public void Advance_CrisisDeclared_ReachesOneAfterTheDurationAndStays()
        {
            var blend = new CrisisBlend(Duration) { Declared = true };

            blend.Advance(Duration);
            blend.Advance(Duration);

            Assert.That(blend.Value, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Advance_HalfTheDuration_IsHalfWay()
        {
            var blend = new CrisisBlend(Duration) { Declared = true };

            blend.Advance(Duration / 2f);

            Assert.That(blend.Value, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Advance_CrisisLiftedHalfWay_GoesBackFromThere()
        {
            var blend = new CrisisBlend(Duration) { Declared = true };
            blend.Advance(Duration / 2f);

            blend.Declared = false;
            blend.Advance(Duration / 4f);

            Assert.That(blend.Value, Is.EqualTo(0.25f).Within(Tolerance));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Constructor_DurationNotPositive_Throws(float duration)
        {
            Assert.That(() => new CrisisBlend(duration), Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
