using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Clock
{
    /// <summary>
    /// The tuned values of the game clock (loaded from clock.json, ADR 0005). Immutable: the
    /// constructor throws on a value the clock could not work with, so a bad file fails at load time.
    /// Parameter names are the keys of the file, so an error message names the key to fix.
    /// </summary>
    public sealed class ClockSettings
    {
        private readonly double[] _speedLevels;

        /// <param name="stepsPerGameSecond">How many simulation steps make one game second.</param>
        /// <param name="baseTempo">Game seconds that pass in one real second at speed level 1.</param>
        /// <param name="speedLevels">Multipliers of the base tempo the player can pick, strictly increasing.</param>
        /// <param name="defaultSpeedLevelIndex">Index in <paramref name="speedLevels"/> the clock starts at.</param>
        /// <param name="maxStepsPerAdvance">Most steps one call to Advance hands out; the rest is dropped.</param>
        public ClockSettings(
            int stepsPerGameSecond,
            double baseTempo,
            IReadOnlyList<double> speedLevels,
            int defaultSpeedLevelIndex,
            int maxStepsPerAdvance)
        {
            CheckIntRange(stepsPerGameSecond, ClockLimits.MinStepsPerGameSecond, ClockLimits.MaxStepsPerGameSecond,
                nameof(stepsPerGameSecond));
            CheckNumberRange(baseTempo, ClockLimits.MinBaseTempo, ClockLimits.MaxBaseTempo, nameof(baseTempo));
            CheckSpeedLevels(speedLevels);
            CheckIntRange(defaultSpeedLevelIndex, 0, speedLevels.Count - 1, nameof(defaultSpeedLevelIndex));
            CheckIntRange(maxStepsPerAdvance, ClockLimits.MinStepsPerAdvance, ClockLimits.MaxStepsPerAdvance,
                nameof(maxStepsPerAdvance));

            StepsPerGameSecond = stepsPerGameSecond;
            BaseTempo = baseTempo;
            _speedLevels = CopyOf(speedLevels);
            DefaultSpeedLevelIndex = defaultSpeedLevelIndex;
            MaxStepsPerAdvance = maxStepsPerAdvance;
        }

        public int StepsPerGameSecond { get; }

        public double BaseTempo { get; }

        public IReadOnlyList<double> SpeedLevels => _speedLevels;

        public int DefaultSpeedLevelIndex { get; }

        public int MaxStepsPerAdvance { get; }

        /// <summary>Game seconds per real second at a speed level: the base tempo times the level.</summary>
        public double GameSecondsPerRealSecond(int speedLevelIndex)
        {
            return BaseTempo * _speedLevels[speedLevelIndex];
        }

        /// <summary>Simulation steps per real second at a speed level.</summary>
        public double StepsPerRealSecond(int speedLevelIndex)
        {
            return GameSecondsPerRealSecond(speedLevelIndex) * StepsPerGameSecond;
        }

        private static void CheckIntRange(int value, int min, int max, string name)
        {
            if (value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(name, value, $"must be between {min} and {max}");
            }
        }

        private static void CheckNumberRange(double value, double min, double max, string name)
        {
            // Written so that NaN fails too: every comparison with NaN is false.
            if (!(value >= min && value <= max))
            {
                throw new ArgumentOutOfRangeException(name, value, $"must be between {min} and {max}");
            }
        }

        private static void CheckSpeedLevels(IReadOnlyList<double> levels)
        {
            const string name = "speedLevels";
            if (levels == null)
            {
                throw new ArgumentNullException(name);
            }

            CheckIntRange(levels.Count, ClockLimits.MinSpeedLevelCount, ClockLimits.MaxSpeedLevelCount, name + " count");
            for (int i = 0; i < levels.Count; i++)
            {
                CheckNumberRange(levels[i], ClockLimits.MinSpeedLevel, ClockLimits.MaxSpeedLevel, $"{name}[{i}]");
                if (i > 0 && levels[i] <= levels[i - 1])
                {
                    throw new ArgumentException($"{name}[{i}] must be greater than {name}[{i - 1}]", name);
                }
            }
        }

        private static double[] CopyOf(IReadOnlyList<double> values)
        {
            var copy = new double[values.Count];
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = values[i];
            }

            return copy;
        }
    }
}
