using Cybertrap.Core.Alerts;

namespace Cybertrap.Tests.EditMode.Alerts
{
    /// <summary>A two alert catalog for the tests.</summary>
    internal static class AlertSample
    {
        public const string Noise = "noise";
        public const string Attack = "attack";

        public static AlertCatalog Catalog()
        {
            return new AlertCatalog(new[]
            {
                new AlertDefinition(Noise, "Noise", "EDR", AlertSeverity.Info, false),
                new AlertDefinition(Attack, "Attack", "SIEM", AlertSeverity.Critical, true),
            });
        }
    }
}
