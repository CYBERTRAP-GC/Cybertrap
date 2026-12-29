namespace Cybertrap.Core.Market
{
    /// <summary>The budget and what it buys (part of economy.json). Read by the budget task.</summary>
    public sealed class PowerUpSettings
    {
        public int StartingBudgetUnits { get; set; }

        public int PlaybookCostUnits { get; set; }

        public int ResponseProviderCostUnits { get; set; }

        public int ResponseProviderDurationGameSeconds { get; set; }

        public double ResponseProviderAnalysisSpeedFactor { get; set; }

        public int OfflineBackupsCostUnits { get; set; }

        public int InsuranceCostUnits { get; set; }

        public int ReinforcementCostUnits { get; set; }

        public int ReinforcementDurationGameSeconds { get; set; }

        /// <summary>Throws on a value out of range, naming the key of the file.</summary>
        public void Check()
        {
            Units(StartingBudgetUnits, "startingBudgetUnits");
            Units(PlaybookCostUnits, "playbookCostUnits");
            Units(ResponseProviderCostUnits, "responseProviderCostUnits");
            Duration(ResponseProviderDurationGameSeconds, "responseProviderDurationGameSeconds");
            SettingsCheck.Range(ResponseProviderAnalysisSpeedFactor, 1, MarketLimits.MaxSpeedFactor,
                "responseProviderAnalysisSpeedFactor");
            Units(OfflineBackupsCostUnits, "offlineBackupsCostUnits");
            Units(InsuranceCostUnits, "insuranceCostUnits");
            Units(ReinforcementCostUnits, "reinforcementCostUnits");
            Duration(ReinforcementDurationGameSeconds, "reinforcementDurationGameSeconds");
        }

        private static void Units(int value, string key)
        {
            SettingsCheck.Range(value, 0, MarketLimits.MaxBudgetUnits, key);
        }

        private static void Duration(int value, string key)
        {
            SettingsCheck.Range(value, 0, MarketLimits.MaxDurationGameSeconds, key);
        }
    }
}
