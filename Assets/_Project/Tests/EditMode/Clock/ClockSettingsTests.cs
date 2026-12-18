using System;
using Cybertrap.Core.Clock;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Clock
{
    public sealed class ClockSettingsTests
    {
        private static ClockSettings Make(
            int stepsPerGameSecond = 2,
            double baseTempo = 10,
            double[] speedLevels = null,
            int defaultSpeedLevelIndex = 0,
            int maxStepsPerAdvance = 20)
        {
            return new ClockSettings(
                stepsPerGameSecond, baseTempo, speedLevels ?? new[] { 1.0, 2.0, 4.0 }, defaultSpeedLevelIndex, maxStepsPerAdvance);
        }

        [Test]
        public void Constructor_ValidValues_KeepsThem()
        {
            ClockSettings settings = Make();

            Assert.That(settings.StepsPerGameSecond, Is.EqualTo(2));
            Assert.That(settings.BaseTempo, Is.EqualTo(10));
            Assert.That(settings.SpeedLevels, Is.EqualTo(new[] { 1.0, 2.0, 4.0 }));
            Assert.That(settings.MaxStepsPerAdvance, Is.EqualTo(20));
        }

        [Test]
        public void StepsPerRealSecond_SpeedLevel_IsStepsTimesBaseTempoTimesLevel()
        {
            ClockSettings settings = Make(stepsPerGameSecond: 2, baseTempo: 10);

            Assert.That(settings.GameSecondsPerRealSecond(2), Is.EqualTo(40));
            Assert.That(settings.StepsPerRealSecond(2), Is.EqualTo(80));
        }

        [Test]
        public void Constructor_CallerChangesTheListAfterwards_SettingsDoNotChange()
        {
            double[] levels = { 1, 2 };
            ClockSettings settings = Make(speedLevels: levels);

            levels[0] = 99;

            Assert.That(settings.SpeedLevels[0], Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(ClockLimits.MaxStepsPerGameSecond + 1)]
        public void Constructor_StepsPerGameSecondOutOfRange_Throws(int value)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Make(stepsPerGameSecond: value));

            Assert.That(exception.ParamName, Is.EqualTo("stepsPerGameSecond"));
        }

        [TestCase(0.0)]
        [TestCase(-5.0)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        [TestCase(ClockLimits.MaxBaseTempo * 2)]
        public void Constructor_BaseTempoInvalid_Throws(double value)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Make(baseTempo: value));

            Assert.That(exception.ParamName, Is.EqualTo("baseTempo"));
        }

        [Test]
        public void Constructor_NoSpeedLevel_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Make(speedLevels: new double[0]));
        }

        [Test]
        public void Constructor_NullSpeedLevels_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ClockSettings(1, 1, null, 0, 1));
        }

        [Test]
        public void Constructor_TooManySpeedLevels_Throws()
        {
            var levels = new double[ClockLimits.MaxSpeedLevelCount + 1];
            for (int i = 0; i < levels.Length; i++)
            {
                levels[i] = i + 1;
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => Make(speedLevels: levels));
        }

        [TestCase(1.0, 1.0)]
        [TestCase(2.0, 1.0)]
        public void Constructor_SpeedLevelsNotIncreasing_Throws(double first, double second)
        {
            Assert.Throws<ArgumentException>(() => Make(speedLevels: new[] { first, second }));
        }

        [TestCase(0.0)]
        [TestCase(-1.0)]
        [TestCase(double.NaN)]
        public void Constructor_SpeedLevelInvalid_Throws(double level)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Make(speedLevels: new[] { 1.0, level }));
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void Constructor_DefaultSpeedLevelIndexOutsideTheLevels_Throws(int index)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Make(defaultSpeedLevelIndex: index));

            Assert.That(exception.ParamName, Is.EqualTo("defaultSpeedLevelIndex"));
        }

        [TestCase(0)]
        [TestCase(ClockLimits.MaxStepsPerAdvance + 1)]
        public void Constructor_MaxStepsPerAdvanceOutOfRange_Throws(int value)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Make(maxStepsPerAdvance: value));

            Assert.That(exception.ParamName, Is.EqualTo("maxStepsPerAdvance"));
        }
    }
}
