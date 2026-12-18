using System.IO;
using Cybertrap.Content.Balance;
using Cybertrap.Core.Clock;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Balance
{
    /// <summary>Loads the real clock.json: a typo or an out-of-range value in the shipped file fails here, not in game.</summary>
    public sealed class ClockBalanceFileTests
    {
        private const string BalanceFolder = "_Project/Data/Balance";
        private const string ClockFile = "clock.json";

        private static BalanceLoadResult<ClockSettings> LoadRealFile()
        {
            string path = Path.Combine(Application.dataPath, BalanceFolder, ClockFile);
            return ClockBalanceLoader.Load(new BalanceSource(ClockFile, File.ReadAllText(path)));
        }

        [Test]
        public void ClockFile_Shipped_LoadsWithoutError()
        {
            BalanceLoadResult<ClockSettings> result = LoadRealFile();

            Assert.That(result.IsSuccess, Is.True, string.Join(" | ", result.Errors));
        }

        [Test]
        public void ClockFile_Shipped_StartsAtTheFirstSpeedLevelAndRuns()
        {
            ClockSettings settings = LoadRealFile().Settings;
            var clock = new GameClock(settings);

            int steps = clock.Advance(1);

            Assert.That(clock.SpeedLevel, Is.EqualTo(settings.SpeedLevels[settings.DefaultSpeedLevelIndex]));
            Assert.That(steps, Is.GreaterThan(0));
        }
    }
}
