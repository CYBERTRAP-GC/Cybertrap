using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Newtonsoft.Json;

namespace Cybertrap.Content.Alerts
{
    /// <summary>Reads the alert script file and checks every id it names against the catalog and the IT model.</summary>
    public static class AlertScriptLoader
    {
        public static AlertLoadResult<AlertScript> Load(string json, AlertCatalog catalog, ItModel model)
        {
            var errors = new List<string>();
            AlertScriptJson file = Parse(json, errors);
            if (file == null)
            {
                return AlertLoadResult<AlertScript>.Failure(errors);
            }

            if (file.SchemaVersion != AlertContentConstants.ScriptSchemaVersion)
            {
                errors.Add($"schemaVersion must be {AlertContentConstants.ScriptSchemaVersion}");
            }

            Dictionary<HostState, string> byState = ReadStates(file, catalog, errors);
            List<ScriptedCue> cues = ReadCues(file, catalog, model, errors);
            return errors.Count > 0
                ? AlertLoadResult<AlertScript>.Failure(errors)
                : AlertLoadResult<AlertScript>.Success(new AlertScript(cues, byState));
        }

        private static AlertScriptJson Parse(string json, List<string> errors)
        {
            var settings = new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error };
            try
            {
                AlertScriptJson file = JsonConvert.DeserializeObject<AlertScriptJson>(json ?? string.Empty, settings);
                if (file == null)
                {
                    errors.Add("the file is empty");
                }

                return file;
            }
            catch (JsonException exception)
            {
                errors.Add(exception.Message);
                return null;
            }
        }

        private static Dictionary<HostState, string> ReadStates(
            AlertScriptJson file, AlertCatalog catalog, List<string> errors)
        {
            var byState = new Dictionary<HostState, string>();
            if (file.AlertOnHostState == null)
            {
                return byState;
            }

            foreach (KeyValuePair<string, string> entry in file.AlertOnHostState)
            {
                if (!TryReadName(entry.Key, out HostState state))
                {
                    errors.Add($"alertOnHostState: unknown host state '{entry.Key}'");
                }
                else if (!catalog.Contains(entry.Value))
                {
                    errors.Add($"alertOnHostState: unknown alert '{entry.Value}'");
                }
                else
                {
                    byState[state] = entry.Value;
                }
            }

            return byState;
        }

        private static List<ScriptedCue> ReadCues(
            AlertScriptJson file, AlertCatalog catalog, ItModel model, List<string> errors)
        {
            var cues = new List<ScriptedCue>();
            int count = file.Cues?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                ScriptedCue cue = ReadCue(file.Cues[i], $"cues[{i}]", catalog, model, errors);
                if (cue != null)
                {
                    Insert(cues, cue);
                }
            }

            return cues;
        }

        // Keeps the list in time order; cues of the same second stay in file order.
        private static void Insert(List<ScriptedCue> cues, ScriptedCue cue)
        {
            int position = cues.Count;
            while (position > 0 && cues[position - 1].AtGameSeconds > cue.AtGameSeconds)
            {
                position--;
            }

            cues.Insert(position, cue);
        }

        private static ScriptedCue ReadCue(
            AlertScriptJson.CueJson json, string where, AlertCatalog catalog, ItModel model, List<string> errors)
        {
            if (json == null)
            {
                errors.Add($"{where}: is empty");
                return null;
            }

            int before = errors.Count;
            if (json.AtGameSeconds < 0)
            {
                errors.Add($"{where}: atGameSeconds cannot be negative");
            }

            if (json.Alert != null && !catalog.Contains(json.Alert))
            {
                errors.Add($"{where}: unknown alert '{json.Alert}'");
            }

            int host = ReadHost(json.Host, where, model, errors);
            ScriptedHostAction action = ReadAction(json, where, errors);
            return errors.Count > before ? null : new ScriptedCue(json.AtGameSeconds, host, json.Alert, action);
        }

        private static int ReadHost(string id, string where, ItModel model, List<string> errors)
        {
            if (id == null)
            {
                return AlertRaised.NoHost;
            }

            if (!model.HostIds.TryGetIndex(id, out int index))
            {
                errors.Add($"{where}: unknown host '{id}'");
                return AlertRaised.NoHost;
            }

            return index;
        }

        private static ScriptedHostAction ReadAction(AlertScriptJson.CueJson json, string where, List<string> errors)
        {
            if (json.Action == null)
            {
                if (json.Alert == null)
                {
                    errors.Add($"{where}: needs an alert or an action");
                }

                return ScriptedHostAction.None;
            }

            if (!TryReadName(json.Action, out ScriptedHostAction action))
            {
                errors.Add($"{where}: unknown action '{json.Action}'");
            }
            else if (json.Host == null)
            {
                errors.Add($"{where}: an action needs a host");
            }

            return action;
        }

        // Not Enum.TryParse, which would also accept numbers.
        private static bool TryReadName<T>(string name, out T value) where T : struct
        {
            foreach (T candidate in (T[])Enum.GetValues(typeof(T)))
            {
                if (string.Equals(candidate.ToString(), name, StringComparison.OrdinalIgnoreCase))
                {
                    value = candidate;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}
