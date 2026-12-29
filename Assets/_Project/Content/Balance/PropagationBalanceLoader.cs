using System;
using System.Collections.Generic;
using Cybertrap.Core.Propagation;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Balance
{
    /// <summary>Reads propagation.json (and its optional overlays) into the settings of the spread.</summary>
    public static class PropagationBalanceLoader
    {
        /// <param name="file">propagation.json.</param>
        /// <param name="overlays">Files that change some of its keys (difficulty), applied in this order; may be null.</param>
        public static BalanceLoadResult<PropagationSettings> Load(
            BalanceSource file, IReadOnlyList<BalanceSource> overlays = null)
        {
            var errors = new List<string>();
            JObject merged = BalanceDocument.Load(file, overlays, errors);
            PropagationSettings settings = merged == null
                ? null
                : Build(merged, BalanceDocument.Label(file, overlays), errors);
            return settings != null
                ? BalanceLoadResult<PropagationSettings>.Success(settings)
                : BalanceLoadResult<PropagationSettings>.Failure(errors);
        }

        private static PropagationSettings Build(JObject merged, string label, List<string> errors)
        {
            var reader = new BalanceObject(merged, label, errors);
            int tickPeriod = reader.ReadInt("tickPeriodGameSeconds");
            var rates = new SpreadRates(
                reader.ReadNumber("sameVlanRatePerGameMinute"),
                reader.ReadNumber("allowedFlowRatePerGameMinute"),
                reader.ReadNumber("interSiteFlowRatePerGameMinute"),
                reader.ReadNumber("domainDeploymentRatePerGameMinute"));
            int deploymentDelay = reader.ReadInt("domainDeploymentDelayGameSeconds");
            double edrRateFactor = reader.ReadNumber("edrRateFactor");
            var encryptionDelay = new DelayRange(
                reader.ReadInt("encryptionDelayMinGameSeconds"), reader.ReadInt("encryptionDelayMaxGameSeconds"));
            int alertChance = reader.ReadInt("edrAlertChancePercent");
            var alertDelay = new DelayRange(
                reader.ReadInt("edrAlertDelayMinGameSeconds"), reader.ReadInt("edrAlertDelayMaxGameSeconds"));
            int alertsPerVlan = reader.ReadInt("detectionAlertsPerVlan");
            reader.ReportUnknownKeys();
            if (errors.Count > 0)
            {
                return null;
            }

            try
            {
                return new PropagationSettings(
                    tickPeriod, rates, deploymentDelay, edrRateFactor, encryptionDelay, alertChance, alertDelay,
                    alertsPerVlan);
            }
            catch (ArgumentException exception)
            {
                errors.Add($"{label}: {exception.Message}");
                return null;
            }
        }
    }
}
