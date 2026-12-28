using System.IO;
using Cybertrap.Content.Balance;
using Cybertrap.Core.Market;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Balance
{
    /// <summary>The real economy.json, and what a bad value in it gives.</summary>
    public sealed class EconomyBalanceTests
    {
        private const string FileName = "economy.json";

        private static string RealFile()
        {
            return DataFiles.Read(Path.Combine("_Project/Data/Balance", FileName));
        }

        private static BalanceLoadResult<EconomySettings> Load(string json)
        {
            return EconomyBalanceLoader.Load(new BalanceSource(FileName, json));
        }

        [Test]
        public void EconomyFile_Shipped_LoadsAndGoesFromStartDownToDefeat()
        {
            BalanceLoadResult<EconomySettings> result = Load(RealFile());

            Assert.That(result.IsSuccess, Is.True, string.Join(" | ", result.Errors));
            StockLevels levels = result.Settings.Stock.Levels;
            Assert.That(levels.DefeatBelow, Is.LessThan(levels.RecoveryCeiling));
            Assert.That(levels.RecoveryCeiling, Is.LessThan(levels.Start));
        }

        [TestCase("\"startPrice\": 100", "\"startPrice\": 0", "startPrice")]
        [TestCase("\"defeatBelowPrice\": 60", "\"defeatBelowPrice\": 101", "defeatBelowPrice")]
        [TestCase("\"recoveryCeilingPrice\": 85", "\"recoveryCeilingPrice\": 50", "recoveryCeilingPrice")]
        [TestCase("\"fullEncryptionPriceLoss\": 45", "\"fullEncryptionPriceLoss\": -1", "fullEncryptionPriceLoss")]
        [TestCase("\"playbookCostUnits\": 10", "\"playbookCostUnits\": -10", "playbookCostUnits")]
        [TestCase("\"insuranceCostUnits\": 30", "\"insurance\": 30", "insurance")]
        public void Load_BadValueOrKey_FailsNamingIt(string from, string to, string expected)
        {
            BalanceLoadResult<EconomySettings> result = Load(RealFile().Replace(from, to));

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(string.Join(" | ", result.Errors), Does.Contain(expected));
        }
    }
}
