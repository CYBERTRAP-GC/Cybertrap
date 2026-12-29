using System;
using System.Collections.Generic;
using Cybertrap.Core.Market;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Balance
{
    /// <summary>Reads economy.json (and its optional overlays) into the settings of the price and the budget.</summary>
    public static class EconomyBalanceLoader
    {
        /// <param name="file">economy.json.</param>
        /// <param name="overlays">Files that change some of its keys (difficulty), applied in this order; may be null.</param>
        public static BalanceLoadResult<EconomySettings> Load(
            BalanceSource file, IReadOnlyList<BalanceSource> overlays = null)
        {
            var errors = new List<string>();
            JObject merged = BalanceDocument.Load(file, overlays, errors);
            EconomySettings settings = merged == null
                ? null
                : Build(merged, BalanceDocument.Label(file, overlays), errors);
            return settings != null
                ? BalanceLoadResult<EconomySettings>.Success(settings)
                : BalanceLoadResult<EconomySettings>.Failure(errors);
        }

        private static EconomySettings Build(JObject merged, string label, List<string> errors)
        {
            var reader = new BalanceObject(merged, label, errors);
            double start = reader.ReadNumber("startPrice");
            double defeatBelow = reader.ReadNumber("defeatBelowPrice");
            double ceiling = reader.ReadNumber("recoveryCeilingPrice");
            double outageLoss = reader.ReadNumber("fullOutagePriceLossPerGameMinute");
            double encryptionLoss = reader.ReadNumber("fullEncryptionPriceLoss");
            double restorationGain = reader.ReadNumber("fullRestorationPriceGain");
            StockChanges changes = ReadChanges(reader);
            PowerUpSettings powerUps = ReadPowerUps(reader);
            reader.ReportUnknownKeys();
            if (errors.Count > 0)
            {
                return null;
            }

            try
            {
                var stock = new StockSettings(
                    new StockLevels(start, defeatBelow, ceiling),
                    new StockRates(outageLoss, encryptionLoss, restorationGain),
                    changes);
                return new EconomySettings(stock, powerUps);
            }
            catch (ArgumentException exception)
            {
                errors.Add($"{label}: {exception.Message}");
                return null;
            }
        }

        private static StockChanges ReadChanges(BalanceObject reader)
        {
            return new StockChanges
            {
                RansomNote = reader.ReadNumber("ransomNotePriceChange"),
                NewSiteHit = reader.ReadNumber("newSiteHitPriceChange"),
                MarketSiteHit = reader.ReadNumber("londonHitPriceChange"),
                DataLeak = reader.ReadNumber("dataLeakPriceChange"),
                ClumsyStatement = reader.ReadNumber("clumsyStatementPriceChange"),
                LateNotification = reader.ReadNumber("lateNotificationPriceChange"),
                GoodCommunication = reader.ReadNumber("goodCommunicationPriceChange"),
                SpreadStopped = reader.ReadNumber("spreadStoppedPriceChange"),
                BossStepPassed = reader.ReadNumber("bossStepPassedPriceChange"),
            };
        }

        private static PowerUpSettings ReadPowerUps(BalanceObject reader)
        {
            return new PowerUpSettings
            {
                StartingBudgetUnits = reader.ReadInt("startingBudgetUnits"),
                PlaybookCostUnits = reader.ReadInt("playbookCostUnits"),
                ResponseProviderCostUnits = reader.ReadInt("responseProviderCostUnits"),
                ResponseProviderDurationGameSeconds = reader.ReadInt("responseProviderDurationGameSeconds"),
                ResponseProviderAnalysisSpeedFactor = reader.ReadNumber("responseProviderAnalysisSpeedFactor"),
                OfflineBackupsCostUnits = reader.ReadInt("offlineBackupsCostUnits"),
                InsuranceCostUnits = reader.ReadInt("insuranceCostUnits"),
                ReinforcementCostUnits = reader.ReadInt("reinforcementCostUnits"),
                ReinforcementDurationGameSeconds = reader.ReadInt("reinforcementDurationGameSeconds"),
            };
        }
    }
}
