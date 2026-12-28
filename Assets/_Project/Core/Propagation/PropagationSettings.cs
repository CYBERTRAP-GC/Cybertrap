using System;

namespace Cybertrap.Core.Propagation
{
    /// <summary>
    /// The tuned values of the spread (loaded from propagation.json, ADR 0005). The constructor throws
    /// on a value out of range, naming the key of the file.
    /// </summary>
    public sealed class PropagationSettings
    {
        public PropagationSettings(
            int tickPeriodGameSeconds, SpreadRates rates, int domainDeploymentDelayGameSeconds, double edrRateFactor,
            DelayRange encryptionDelay, int edrAlertChancePercent, DelayRange edrAlertDelay,
            int detectionAlertsPerVlan)
        {
            Check(tickPeriodGameSeconds, PropagationLimits.MinTickPeriodGameSeconds,
                PropagationLimits.MaxTickPeriodGameSeconds, "tickPeriodGameSeconds");
            CheckRate(rates.SameVlan, "sameVlanRatePerGameMinute");
            CheckRate(rates.AllowedFlow, "allowedFlowRatePerGameMinute");
            CheckRate(rates.InterSiteFlow, "interSiteFlowRatePerGameMinute");
            CheckRate(rates.DomainDeployment, "domainDeploymentRatePerGameMinute");
            Check(domainDeploymentDelayGameSeconds, 0, PropagationLimits.MaxDelayGameSeconds,
                "domainDeploymentDelayGameSeconds");
            Check(edrRateFactor, 0, 1, "edrRateFactor");
            CheckRange(encryptionDelay, "encryptionDelay");
            Check(edrAlertChancePercent, 0, PropagationLimits.MaxPercent, "edrAlertChancePercent");
            CheckRange(edrAlertDelay, "edrAlertDelay");
            Check(detectionAlertsPerVlan, 0, PropagationLimits.MaxAlertsPerVlan, "detectionAlertsPerVlan");
            TickPeriodGameSeconds = tickPeriodGameSeconds;
            Rates = rates;
            DomainDeploymentDelayGameSeconds = domainDeploymentDelayGameSeconds;
            EdrRateFactor = edrRateFactor;
            EncryptionDelay = encryptionDelay;
            EdrAlertChancePercent = edrAlertChancePercent;
            EdrAlertDelay = edrAlertDelay;
            DetectionAlertsPerVlan = detectionAlertsPerVlan;
        }

        /// <summary>How often each host that can be reached draws.</summary>
        public int TickPeriodGameSeconds { get; }

        public SpreadRates Rates { get; }

        /// <summary>How long a domain controller has to be held before it deploys the attack.</summary>
        public int DomainDeploymentDelayGameSeconds { get; }

        /// <summary>What an EDR leaves of the force of an attack on its host.</summary>
        public double EdrRateFactor { get; }

        public DelayRange EncryptionDelay { get; }

        public int EdrAlertChancePercent { get; }

        public DelayRange EdrAlertDelay { get; }

        /// <summary>Most alerts of one kind the engine raises on its own for one VLAN.</summary>
        public int DetectionAlertsPerVlan { get; }

        private static void CheckRate(double value, string key)
        {
            Check(value, 0, PropagationLimits.MaxRatePerGameMinute, key);
        }

        private static void CheckRange(DelayRange range, string key)
        {
            Check(range.Min, 0, PropagationLimits.MaxDelayGameSeconds, key + "MinGameSeconds");
            Check(range.Max, range.Min, PropagationLimits.MaxDelayGameSeconds, key + "MaxGameSeconds");
        }

        // Written so that NaN fails too: every comparison with NaN is false.
        private static void Check(double value, double min, double max, string key)
        {
            if (!(value >= min && value <= max))
            {
                throw new ArgumentOutOfRangeException(key, value, $"must be between {min} and {max}");
            }
        }
    }
}
