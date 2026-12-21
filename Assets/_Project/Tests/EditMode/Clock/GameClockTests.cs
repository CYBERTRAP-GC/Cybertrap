using System;
using Cybertrap.Core.Clock;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Clock
{
    /// <summary>
    /// Fixed numbers, no randomness: the clock has none. Frame times are powers of two so the
    /// arithmetic is exact in binary and the tests can compare for equality.
    /// </summary>
    public sealed class GameClockTests
    {
        // 2 steps per game second, 8 game seconds per real second at level 1: 16 steps per real second.
        private const int StepsPerGameSecond = 2;
        private const double BaseTempo = 8;
        private const int StepCap = 40;
        private const double StepsPerRealSecondAtLevel1 = 16;

        private static GameClock MakeClock(int defaultLevel = 0)
        {
            return new GameClock(new ClockSettings(
                StepsPerGameSecond, BaseTempo, new[] { 1.0, 2.0, 4.0 }, defaultLevel, StepCap));
        }

        [Test]
        public void Constructor_NullSettings_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new GameClock(null));
        }

        [Test]
        public void NewClock_StartsAtTheDefaultLevelAtStepZero()
        {
            GameClock clock = MakeClock(defaultLevel: 1);

            Assert.That(clock.StepCount, Is.EqualTo(0));
            Assert.That(clock.GameSeconds, Is.EqualTo(0));
            Assert.That(clock.SpeedLevelIndex, Is.EqualTo(1));
            Assert.That(clock.SpeedLevel, Is.EqualTo(2));
            Assert.That(clock.IsPaused, Is.False);
        }

        [Test]
        public void Advance_OneRealSecond_ReturnsTheStepsOfThatSecond()
        {
            GameClock clock = MakeClock();

            int steps = clock.Advance(1);

            Assert.That(steps, Is.EqualTo(StepsPerRealSecondAtLevel1));
            Assert.That(clock.StepCount, Is.EqualTo(steps));
            Assert.That(clock.GameSeconds, Is.EqualTo(BaseTempo));
        }

        [Test]
        public void Advance_LessThanAStep_CarriesTheRestToTheNextCall()
        {
            GameClock clock = MakeClock();
            double halfStep = 0.5 / StepsPerRealSecondAtLevel1;

            int first = clock.Advance(halfStep);
            int second = clock.Advance(halfStep);

            Assert.That(first, Is.EqualTo(0));
            Assert.That(second, Is.EqualTo(1));
        }

        [TestCase(0, 4)]
        [TestCase(1, 8)]
        [TestCase(2, 16)]
        public void Advance_SpeedLevel_ScalesTheSteps(int level, int expected)
        {
            GameClock clock = MakeClock();
            clock.SetSpeedLevel(level);

            Assert.That(clock.Advance(0.25), Is.EqualTo(expected));
        }

        [Test]
        public void EffectiveSpeed_PerLevel_IsBaseTempoTimesLevel()
        {
            GameClock clock = MakeClock();
            clock.SetSpeedLevel(2);

            Assert.That(clock.EffectiveSpeed, Is.EqualTo(BaseTempo * 4));
        }

        [Test]
        public void SetSpeedLevel_UnknownLevel_ThrowsAndKeepsTheLevel()
        {
            GameClock clock = MakeClock();

            Assert.Throws<ArgumentOutOfRangeException>(() => clock.SetSpeedLevel(3));
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.SetSpeedLevel(-1));
            Assert.That(clock.SpeedLevelIndex, Is.EqualTo(0));
        }

        [Test]
        public void Pause_AdvanceWhilePaused_ReturnsNothingAndEarnsNothing()
        {
            GameClock clock = MakeClock();
            clock.Advance(1);
            long before = clock.StepCount;

            clock.Pause();
            int steps = clock.Advance(10);

            Assert.That(steps, Is.EqualTo(0));
            Assert.That(clock.StepCount, Is.EqualTo(before));
            Assert.That(clock.EffectiveSpeed, Is.EqualTo(0));
        }

        [Test]
        public void Resume_AfterPause_NoCatchUpForThePausedTime()
        {
            GameClock clock = MakeClock();
            clock.Pause();
            clock.Advance(10);

            clock.Resume();

            Assert.That(clock.Advance(1), Is.EqualTo(StepsPerRealSecondAtLevel1));
        }

        [Test]
        public void Pause_ThenResume_KeepsTheSpeedLevel()
        {
            GameClock clock = MakeClock();
            clock.SetSpeedLevel(2);

            clock.Pause();
            clock.Resume();

            Assert.That(clock.SpeedLevelIndex, Is.EqualTo(2));
            Assert.That(clock.EffectiveSpeed, Is.EqualTo(BaseTempo * 4));
        }

        [Test]
        public void Pause_ChangeLevelWhilePaused_AppliesOnResume()
        {
            GameClock clock = MakeClock();
            clock.Pause();

            clock.SetSpeedLevel(1);
            clock.Resume();

            Assert.That(clock.Advance(1), Is.EqualTo(32));
        }

        [Test]
        public void Advance_LongerThanTheCap_ReturnsTheCapAndDropsTheRest()
        {
            GameClock clock = MakeClock();

            int steps = clock.Advance(60);
            int next = clock.Advance(1);

            Assert.That(steps, Is.EqualTo(StepCap));
            Assert.That(clock.StepCount, Is.EqualTo(StepCap + next));
            Assert.That(next, Is.EqualTo(StepsPerRealSecondAtLevel1), "the dropped steps must not come back later");
        }

        [Test]
        public void Advance_HugeFiniteDelta_ReturnsTheCap()
        {
            GameClock clock = MakeClock();

            Assert.That(clock.Advance(double.MaxValue), Is.EqualTo(StepCap));
        }

        [TestCase(double.NaN)]
        [TestCase(-1.0)]
        [TestCase(double.NegativeInfinity)]
        [TestCase(double.PositiveInfinity)]
        [TestCase(0.0)]
        public void Advance_InvalidOrEmptyDelta_IsIgnored(double delta)
        {
            GameClock clock = MakeClock();
            clock.Advance(1);
            ClockState before = clock.Capture();

            int steps = clock.Advance(delta);
            ClockState after = clock.Capture();

            Assert.That(steps, Is.EqualTo(0));
            Assert.That(after.StepCount, Is.EqualTo(before.StepCount));
            Assert.That(after.PendingSteps, Is.EqualTo(before.PendingSteps));
        }

        [TestCase(new[] { 1.0 })]
        [TestCase(new[] { 0.5, 0.5 })]
        [TestCase(new[] { 0.25, 0.25, 0.25, 0.25 })]
        [TestCase(new[] { 0.125, 0.375, 0.5 })]
        [TestCase(new[] { 0.0625, 0.0625, 0.0625, 0.0625, 0.0625, 0.0625, 0.0625, 0.0625, 0.5 })]
        public void Advance_SameTimeSlicedDifferently_SameTotalSteps(double[] slices)
        {
            GameClock clock = MakeClock();
            int total = 0;

            foreach (double slice in slices)
            {
                total += clock.Advance(slice);
            }

            Assert.That(total, Is.EqualTo(StepsPerRealSecondAtLevel1));
            Assert.That(clock.StepCount, Is.EqualTo(total));
        }

        [Test]
        public void Advance_SixtyFramesPerSecondForAMinute_StaysWithinOneStepOfTheExactCount()
        {
            const double frame = 1.0 / 60;
            const int frames = 3600;
            GameClock clock = MakeClock();

            for (int i = 0; i < frames; i++)
            {
                clock.Advance(frame);
            }

            double exact = frames * frame * StepsPerRealSecondAtLevel1;
            Assert.That(clock.StepCount, Is.EqualTo(exact).Within(1));
        }

        [Test]
        public void Advance_ChangingLevelBetweenFrames_UsesTheLevelOfEachFrame()
        {
            GameClock clock = MakeClock();

            int slow = clock.Advance(0.5);
            clock.SetSpeedLevel(1);
            int fast = clock.Advance(0.5);

            Assert.That(slow, Is.EqualTo(8));
            Assert.That(fast, Is.EqualTo(16));
        }

        [Test]
        public void CaptureRestore_RoundTrip_ContinuesTheSameWay()
        {
            GameClock original = MakeClock();
            original.SetSpeedLevel(1);
            original.Advance(0.109375); // 3.5 steps: leaves half a step pending
            original.Pause();
            ClockState state = original.Capture();

            GameClock copy = MakeClock();
            copy.Restore(state);
            original.Resume();
            copy.Resume();

            Assert.That(copy.StepCount, Is.EqualTo(original.StepCount));
            Assert.That(copy.SpeedLevelIndex, Is.EqualTo(1));
            Assert.That(copy.Advance(0.25), Is.EqualTo(original.Advance(0.25)));
            Assert.That(copy.Capture().PendingSteps, Is.EqualTo(original.Capture().PendingSteps));
        }

        [Test]
        public void Restore_KeepsThePausedFlag()
        {
            GameClock original = MakeClock();
            original.Pause();
            GameClock copy = MakeClock();

            copy.Restore(original.Capture());

            Assert.That(copy.IsPaused, Is.True);
        }

        [Test]
        public void Restore_InvalidState_ThrowsAndLeavesTheClockUnchanged()
        {
            GameClock clock = MakeClock();
            clock.Advance(1);
            ClockState before = clock.Capture();

            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Restore(new ClockState(-1, 0, false, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Restore(new ClockState(5, 3, false, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Restore(new ClockState(5, 0, false, 1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Restore(new ClockState(5, 0, false, double.NaN)));
            Assert.That(clock.Capture().StepCount, Is.EqualTo(before.StepCount));
        }
    }
}
