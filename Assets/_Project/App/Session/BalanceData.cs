using Cybertrap.Content.Balance;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Market;
using Cybertrap.Core.Propagation;
using UnityEngine;

namespace Cybertrap.App.Session
{
    /// <summary>The balance files a game session needs, loaded together.</summary>
    internal sealed class BalanceData
    {
        private BalanceData(ClockSettings clock, PropagationSettings propagation, EconomySettings economy)
        {
            Clock = clock;
            Propagation = propagation;
            Economy = economy;
        }

        public ClockSettings Clock { get; }

        public PropagationSettings Propagation { get; }

        public EconomySettings Economy { get; }

        /// <returns>Null when a file has errors; they are then in the console.</returns>
        public static BalanceData Load(
            TextAsset clockFile, TextAsset propagationFile, TextAsset economyFile, Object context)
        {
            var clock = ClockBalanceLoader.Load(new BalanceSource(clockFile.name, clockFile.text));
            var propagation = PropagationBalanceLoader.Load(
                new BalanceSource(propagationFile.name, propagationFile.text));
            var economy = EconomyBalanceLoader.Load(new BalanceSource(economyFile.name, economyFile.text));
            return LoadErrors.Check(clockFile, clock.Errors, context)
                & LoadErrors.Check(propagationFile, propagation.Errors, context)
                & LoadErrors.Check(economyFile, economy.Errors, context)
                    ? new BalanceData(clock.Settings, propagation.Settings, economy.Settings)
                    : null;
        }
    }
}
