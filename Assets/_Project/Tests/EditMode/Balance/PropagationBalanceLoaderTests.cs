using Cybertrap.Content.Balance;
using Cybertrap.Core.Propagation;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Balance
{
    public sealed class PropagationBalanceLoaderTests
    {
        private const string FileName = "propagation.json";

        private static readonly string ValidFile = @"{
            ""schemaVersion"": 1, ""tickPeriodGameSeconds"": 10,
            ""sameVlanRatePerGameMinute"": 0.4, ""allowedFlowRatePerGameMinute"": 0.1,
            ""interSiteFlowRatePerGameMinute"": 0.04, ""domainDeploymentRatePerGameMinute"": 0.06,
            ""domainDeploymentDelayGameSeconds"": 1800, ""edrRateFactor"": 0.5,
            ""encryptionDelayMinGameSeconds"": 600, ""encryptionDelayMaxGameSeconds"": 1800,
            ""edrAlertChancePercent"": 70, ""edrAlertDelayMinGameSeconds"": 120,
            ""edrAlertDelayMaxGameSeconds"": 600, ""detectionAlertsPerVlan"": 3
        }";

        private static BalanceLoadResult<PropagationSettings> Load(string json)
        {
            return PropagationBalanceLoader.Load(new BalanceSource(FileName, json));
        }

        [Test]
        public void Load_ValidFile_GivesItsValues()
        {
            PropagationSettings settings = Load(ValidFile).Settings;

            Assert.That(settings.TickPeriodGameSeconds, Is.EqualTo(10));
            Assert.That(settings.Rates.InterSiteFlow, Is.EqualTo(0.04));
            Assert.That(settings.EncryptionDelay.Max, Is.EqualTo(1800));
            Assert.That(settings.DetectionAlertsPerVlan, Is.EqualTo(3));
        }

        [TestCase("\"edrRateFactor\": 0.5", "\"edrFactor\": 0.5", "edrRateFactor")]
        [TestCase("\"edrRateFactor\": 0.5", "\"edrRateFactor\": 0.5, \"typo\": 1", "typo")]
        [TestCase("\"edrRateFactor\": 0.5", "\"edrRateFactor\": 2", "edrRateFactor")]
        [TestCase("\"tickPeriodGameSeconds\": 10", "\"tickPeriodGameSeconds\": 0", "tickPeriodGameSeconds")]
        [TestCase("\"sameVlanRatePerGameMinute\": 0.4", "\"sameVlanRatePerGameMinute\": -1", "sameVlanRate")]
        [TestCase("MaxGameSeconds\": 1800", "MaxGameSeconds\": 500", "encryptionDelayMaxGameSeconds")]
        [TestCase("\"edrAlertChancePercent\": 70", "\"edrAlertChancePercent\": 101", "edrAlertChancePercent")]
        public void Load_BadValueOrKey_FailsNamingIt(string from, string to, string expected)
        {
            BalanceLoadResult<PropagationSettings> result = Load(ValidFile.Replace(from, to));

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(string.Join(" | ", result.Errors), Does.Contain(expected));
        }
    }
}
