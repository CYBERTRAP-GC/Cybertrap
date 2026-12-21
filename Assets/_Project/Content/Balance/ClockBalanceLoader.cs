using System;
using System.Collections.Generic;
using Cybertrap.Core.Clock;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Balance
{
    /// <summary>Reads clock.json (and its optional overlays) into the settings of the game clock.</summary>
    public static class ClockBalanceLoader
    {
        private const string StepsPerGameSecondKey = "stepsPerGameSecond";
        private const string BaseTempoKey = "baseTempo";
        private const string SpeedLevelsKey = "speedLevels";
        private const string DefaultSpeedLevelIndexKey = "defaultSpeedLevelIndex";
        private const string MaxStepsPerAdvanceKey = "maxStepsPerAdvance";

        /// <param name="file">clock.json.</param>
        /// <param name="overlays">Files that change some of its keys (difficulty, scenario), applied in this order; may be null.</param>
        public static BalanceLoadResult<ClockSettings> Load(BalanceSource file, IReadOnlyList<BalanceSource> overlays = null)
        {
            var errors = new List<string>();
            JObject merged = BalanceDocument.Load(file, overlays, errors);
            if (merged == null)
            {
                return BalanceLoadResult<ClockSettings>.Failure(errors);
            }

            ClockSettings settings = Build(merged, Label(file, overlays), errors);
            return settings != null
                ? BalanceLoadResult<ClockSettings>.Success(settings)
                : BalanceLoadResult<ClockSettings>.Failure(errors);
        }

        // Once overlays are merged an error can come from any of them, so say so.
        private static string Label(BalanceSource file, IReadOnlyList<BalanceSource> overlays)
        {
            if (overlays == null || overlays.Count == 0)
            {
                return file.Name;
            }

            var names = new List<string>();
            foreach (BalanceSource overlay in overlays)
            {
                names.Add(overlay.Name);
            }

            return $"{file.Name} (with {string.Join(", ", names)})";
        }

        private static ClockSettings Build(JObject merged, string label, List<string> errors)
        {
            var reader = new BalanceObject(merged, label, errors);
            int stepsPerGameSecond = reader.ReadInt(StepsPerGameSecondKey);
            double baseTempo = reader.ReadNumber(BaseTempoKey);
            double[] speedLevels = reader.ReadNumberList(SpeedLevelsKey);
            int defaultSpeedLevelIndex = reader.ReadInt(DefaultSpeedLevelIndexKey);
            int maxStepsPerAdvance = reader.ReadInt(MaxStepsPerAdvanceKey);
            reader.ReportUnknownKeys();
            if (errors.Count > 0)
            {
                return null;
            }

            try
            {
                return new ClockSettings(stepsPerGameSecond, baseTempo, speedLevels, defaultSpeedLevelIndex, maxStepsPerAdvance);
            }
            catch (ArgumentException exception)
            {
                errors.Add($"{label}: {exception.Message}");
                return null;
            }
        }
    }
}
