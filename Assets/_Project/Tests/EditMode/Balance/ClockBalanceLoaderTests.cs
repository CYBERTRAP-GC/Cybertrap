using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Balance;
using Cybertrap.Core.Clock;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Balance
{
    public sealed class ClockBalanceLoaderTests
    {
        private const string FileName = "clock.json";
        private const string OverlayName = "overlay0.json";

        private static readonly (string Key, string Value)[] ValidEntries =
        {
            ("schemaVersion", "1"),
            ("stepsPerGameSecond", "2"),
            ("baseTempo", "10"),
            ("speedLevels", "[1, 2, 4]"),
            ("defaultSpeedLevelIndex", "1"),
            ("maxStepsPerAdvance", "30"),
        };

        private static readonly string ValidFile = FileWith();

        /// <summary>The valid file with some values replaced; a null value drops the key, an unknown key is added.</summary>
        private static string FileWith(params (string Key, string Value)[] changes)
        {
            var entries = new List<(string Key, string Value)>(ValidEntries);
            foreach ((string key, string value) in changes)
            {
                int index = entries.FindIndex(entry => entry.Key == key);
                if (index < 0)
                {
                    entries.Add((key, value));
                }
                else if (value == null)
                {
                    entries.RemoveAt(index);
                }
                else
                {
                    entries[index] = (key, value);
                }
            }

            return "{" + string.Join(", ", entries.Select(entry => $"\"{entry.Key}\": {entry.Value}")) + "}";
        }

        private static string Overlay(params (string Key, string Value)[] entries)
        {
            return "{\"schemaVersion\": 1" + string.Concat(entries.Select(entry => $", \"{entry.Key}\": {entry.Value}")) + "}";
        }

        private static BalanceLoadResult<ClockSettings> Load(string json, params string[] overlays)
        {
            List<BalanceSource> sources = overlays
                .Select((text, index) => new BalanceSource("overlay" + index + ".json", text))
                .ToList();
            return ClockBalanceLoader.Load(new BalanceSource(FileName, json), sources);
        }

        private static string ErrorsOf(BalanceLoadResult<ClockSettings> result)
        {
            return string.Join(" | ", result.Errors);
        }

        private static void AssertFails(BalanceLoadResult<ClockSettings> result, params string[] expectedParts)
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Settings, Is.Null);
            foreach (string part in expectedParts)
            {
                Assert.That(ErrorsOf(result), Does.Contain(part));
            }
        }

        [Test]
        public void Load_ValidFile_BuildsTheSettings()
        {
            BalanceLoadResult<ClockSettings> result = Load(ValidFile);

            Assert.That(result.IsSuccess, Is.True, ErrorsOf(result));
            Assert.That(result.Settings.StepsPerGameSecond, Is.EqualTo(2));
            Assert.That(result.Settings.BaseTempo, Is.EqualTo(10));
            Assert.That(result.Settings.SpeedLevels, Is.EqualTo(new[] { 1.0, 2.0, 4.0 }));
            Assert.That(result.Settings.DefaultSpeedLevelIndex, Is.EqualTo(1));
            Assert.That(result.Settings.MaxStepsPerAdvance, Is.EqualTo(30));
        }

        [Test]
        public void Load_NullOverlayList_IsTheSameAsNone()
        {
            BalanceLoadResult<ClockSettings> result = ClockBalanceLoader.Load(new BalanceSource(FileName, ValidFile), null);

            Assert.That(result.IsSuccess, Is.True, ErrorsOf(result));
        }

        [Test]
        public void Load_FractionalNumberForANumberKey_IsAccepted()
        {
            Assert.That(Load(FileWith(("baseTempo", "0.5"))).Settings.BaseTempo, Is.EqualTo(0.5));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void Load_EmptyFile_Fails(string json)
        {
            AssertFails(Load(json), FileName, "empty");
        }

        [TestCase("{ \"schemaVersion\": ")]
        [TestCase("[1, 2]")]
        public void Load_InvalidJson_FailsNamingTheFile(string json)
        {
            AssertFails(Load(json), FileName, "invalid JSON");
        }

        [Test]
        public void Load_DuplicateKey_Fails()
        {
            AssertFails(Load(FileWith(("baseTempo", "10, \"baseTempo\": 20"))), "invalid JSON");
        }

        [Test]
        public void Load_MissingSchemaVersion_Fails()
        {
            AssertFails(Load(FileWith(("schemaVersion", null))), "schemaVersion");
        }

        [TestCase("2")]
        [TestCase("0")]
        [TestCase("\"1\"")]
        [TestCase("1.5")]
        public void Load_UnsupportedSchemaVersion_Fails(string version)
        {
            AssertFails(Load(FileWith(("schemaVersion", version))), "schemaVersion", "not supported");
        }

        [Test]
        public void Load_UnknownKey_FailsNamingTheKey()
        {
            AssertFails(Load(FileWith(("baseTempoo", "3"))), "'baseTempoo'", "unknown key");
        }

        [Test]
        public void Load_MissingKey_FailsNamingTheKey()
        {
            AssertFails(Load(FileWith(("maxStepsPerAdvance", null))), "'maxStepsPerAdvance'", "missing key");
        }

        [TestCase("\"2\"")]
        [TestCase("2.5")]
        [TestCase("2.0")]
        [TestCase("null")]
        [TestCase("true")]
        [TestCase("99999999999")]
        public void Load_WrongTypeForAnInteger_FailsNamingTheKey(string value)
        {
            AssertFails(Load(FileWith(("stepsPerGameSecond", value))), "'stepsPerGameSecond'");
        }

        [TestCase("\"10\"")]
        [TestCase("[10]")]
        [TestCase("null")]
        public void Load_WrongTypeForANumber_FailsNamingTheKey(string value)
        {
            AssertFails(Load(FileWith(("baseTempo", value))), "'baseTempo'", "must be a number");
        }

        [TestCase("1")]
        [TestCase("\"1, 2\"")]
        public void Load_SpeedLevelsNotAList_Fails(string value)
        {
            AssertFails(Load(FileWith(("speedLevels", value))), "'speedLevels'", "list");
        }

        [Test]
        public void Load_SpeedLevelNotANumber_FailsNamingTheIndex()
        {
            AssertFails(Load(FileWith(("speedLevels", "[1, \"2\", 4]"))), "speedLevels[1]");
        }

        [TestCase("baseTempo", "0")]
        [TestCase("baseTempo", "-3")]
        [TestCase("baseTempo", "NaN")]
        [TestCase("stepsPerGameSecond", "0")]
        [TestCase("maxStepsPerAdvance", "0")]
        [TestCase("defaultSpeedLevelIndex", "3")]
        [TestCase("speedLevels", "[]")]
        [TestCase("speedLevels", "[2, 1]")]
        public void Load_ValueOutOfRange_FailsNamingTheFileAndTheKey(string key, string value)
        {
            AssertFails(Load(FileWith((key, value))), FileName, key);
        }

        [Test]
        public void Load_SeveralReadProblems_ReportsThemAllAtOnce()
        {
            string json = "{\"schemaVersion\": 1, \"stepsPerGameSecond\": \"a\", \"baseTempo\": \"b\", \"oops\": 1}";

            AssertFails(Load(json), "'stepsPerGameSecond'", "'baseTempo'", "'speedLevels'", "'oops'");
        }

        [Test]
        public void Load_Overlay_ReplacesOnlyTheKeysItNames()
        {
            BalanceLoadResult<ClockSettings> result = Load(
                ValidFile, Overlay(("baseTempo", "20"), ("maxStepsPerAdvance", "5")));

            Assert.That(result.IsSuccess, Is.True, ErrorsOf(result));
            Assert.That(result.Settings.BaseTempo, Is.EqualTo(20));
            Assert.That(result.Settings.MaxStepsPerAdvance, Is.EqualTo(5));
            Assert.That(result.Settings.StepsPerGameSecond, Is.EqualTo(2));
        }

        [Test]
        public void Load_OverlayArray_IsReplacedAsAWhole()
        {
            BalanceLoadResult<ClockSettings> result = Load(
                ValidFile, Overlay(("speedLevels", "[1, 3]"), ("defaultSpeedLevelIndex", "0")));

            Assert.That(result.IsSuccess, Is.True, ErrorsOf(result));
            Assert.That(result.Settings.SpeedLevels, Is.EqualTo(new[] { 1.0, 3.0 }));
        }

        [Test]
        public void Load_TwoOverlays_AreAppliedInTheGivenOrder()
        {
            string first = Overlay(("baseTempo", "20"));
            string second = Overlay(("baseTempo", "30"));

            Assert.That(Load(ValidFile, first, second).Settings.BaseTempo, Is.EqualTo(30));
            Assert.That(Load(ValidFile, second, first).Settings.BaseTempo, Is.EqualTo(20));
        }

        [Test]
        public void Load_OverlayWithAKeyTheBaseDoesNotHave_Fails()
        {
            AssertFails(Load(ValidFile, Overlay(("newKey", "1"))), OverlayName, "'newKey'", "base file");
        }

        [Test]
        public void Load_OverlayWithoutSchemaVersion_Fails()
        {
            AssertFails(Load(ValidFile, "{\"baseTempo\": 20}"), OverlayName, "schemaVersion");
        }

        [Test]
        public void Load_OverlayWithUnknownSchemaVersion_Fails()
        {
            AssertFails(Load(ValidFile, "{\"schemaVersion\": 7, \"baseTempo\": 20}"), OverlayName, "not supported");
        }

        [Test]
        public void Load_OverlayBreaksARange_FailsNamingTheKeyAndTheOverlay()
        {
            AssertFails(Load(ValidFile, Overlay(("baseTempo", "0"))), "baseTempo", OverlayName);
        }

        [Test]
        public void Load_OverlayWrongType_FailsNamingTheKey()
        {
            AssertFails(Load(ValidFile, Overlay(("baseTempo", "\"fast\""))), "'baseTempo'");
        }

        [Test]
        public void Load_BrokenBaseFileAndBrokenOverlay_ReportsBoth()
        {
            Assert.That(Load("{", "{").Errors, Has.Count.EqualTo(2));
        }
    }
}
