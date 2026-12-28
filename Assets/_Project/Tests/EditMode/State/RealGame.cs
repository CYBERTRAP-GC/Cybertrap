using Cybertrap.Content.Alerts;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;
using Cybertrap.Session;

namespace Cybertrap.Tests.EditMode.State
{
    /// <summary>A game on the real data files, as the boot scene builds it.</summary>
    internal static class RealGame
    {
        private const string BalanceFolder = "_Project/Data/Balance/";

        private static BalanceSource Balance(string name)
        {
            return new BalanceSource(name, DataFiles.Read(BalanceFolder + name));
        }

        public static GameSession NewSession(ulong seed, bool teamMode = false)
        {
            ItModel model = ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath)).Model;
            AlertCatalog catalog = AlertCatalogCsvReader.Read(DataFiles.Read(DataFiles.PrototypeAlertsPath)).Value;
            return new GameSession(new SessionSetup
            {
                Model = model,
                Catalog = catalog,
                Script = AlertScriptLoader.Load(
                    DataFiles.Read(DataFiles.PrototypeAlertScriptPath), catalog, model).Value,
                Clock = ClockBalanceLoader.Load(Balance("clock.json")).Settings,
                Propagation = PropagationBalanceLoader.Load(Balance("propagation.json")).Settings,
                Economy = EconomyBalanceLoader.Load(Balance("economy.json")).Settings,
                Seed = seed,
                TeamMode = teamMode,
            });
        }
    }
}
