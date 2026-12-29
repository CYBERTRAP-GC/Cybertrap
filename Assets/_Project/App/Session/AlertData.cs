using Cybertrap.Content.Alerts;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;
using Cybertrap.Session;
using UnityEngine;

namespace Cybertrap.App.Session
{
    /// <summary>The files the alerts are played from: the IT model, the alert catalog and the alert script.</summary>
    internal sealed class AlertData
    {
        private AlertData(ItModel model, AlertCatalog catalog, AlertScript script)
        {
            Model = model;
            Catalog = catalog;
            Script = script;
        }

        public ItModel Model { get; }

        public AlertCatalog Catalog { get; }

        public AlertScript Script { get; }

        public SessionSetup NewSetup(
            ClockSettings clock, PropagationSettings propagation, ulong seed, bool teamMode)
        {
            return new SessionSetup
            {
                Model = Model,
                Catalog = Catalog,
                Script = Script,
                Clock = clock,
                Propagation = propagation,
                Seed = seed,
                TeamMode = teamMode,
            };
        }

        /// <returns>Null when a file has errors; they are then in the console.</returns>
        public static AlertData Load(
            TextAsset modelFile, TextAsset catalogFile, TextAsset scriptFile, Object context)
        {
            ItModelLoadResult model = ItModelLoader.Load(modelFile.text);
            AlertLoadResult<AlertCatalog> catalog = AlertCatalogCsvReader.Read(catalogFile.text);
            if (!LoadErrors.Check(modelFile, model.Errors, context)
                | !LoadErrors.Check(catalogFile, catalog.Errors, context))
            {
                return null;
            }

            // The script names alerts of the catalog and hosts of the model, so it is read last.
            AlertLoadResult<AlertScript> script = AlertScriptLoader.Load(scriptFile.text, catalog.Value, model.Model);
            return LoadErrors.Check(scriptFile, script.Errors, context)
                ? new AlertData(model.Model, catalog.Value, script.Value)
                : null;
        }
    }
}
