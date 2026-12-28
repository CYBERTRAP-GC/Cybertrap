using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Balance
{
    /// <summary>
    /// The generic half of reading a balance domain: parse the base file, check its
    /// schemaVersion, then apply the optional overlays in the order given. An overlay keeps only
    /// the keys it changes: a key the base file does not have is an error, objects merge key by
    /// key, and arrays and values are replaced whole.
    /// </summary>
    internal static class BalanceDocument
    {
        private static readonly JsonLoadSettings LoadSettings = new JsonLoadSettings
        {
            DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error,
        };

        /// <summary>Returns the merged object, or null with the reasons added to <paramref name="errors"/>.</summary>
        public static JObject Load(BalanceSource baseFile, IReadOnlyList<BalanceSource> overlays, List<string> errors)
        {
            // Every file is read even after a failure, so one run reports all that is wrong.
            JObject merged = ParseFile(baseFile, errors);
            bool ok = merged != null;
            foreach (BalanceSource overlay in overlays ?? new BalanceSource[0])
            {
                JObject changes = ParseFile(overlay, errors);
                if (changes == null)
                {
                    ok = false;
                }
                else if (ok)
                {
                    ok = Merge(merged, changes, overlay.Name, string.Empty, errors);
                }
            }

            return ok ? merged : null;
        }

        /// <summary>The name to quote: once overlays are merged an error can come from any of them.</summary>
        public static string Label(BalanceSource baseFile, IReadOnlyList<BalanceSource> overlays)
        {
            if (overlays == null || overlays.Count == 0)
            {
                return baseFile.Name;
            }

            var names = new List<string>();
            foreach (BalanceSource overlay in overlays)
            {
                names.Add(overlay.Name);
            }

            return $"{baseFile.Name} (with {string.Join(", ", names)})";
        }

        private static JObject ParseFile(BalanceSource source, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(source.Json))
            {
                errors.Add($"{source.Name}: the file is empty");
                return null;
            }

            JObject file;
            try
            {
                file = JObject.Parse(source.Json, LoadSettings);
            }
            catch (JsonException exception)
            {
                errors.Add($"{source.Name}: invalid JSON: {exception.Message}");
                return null;
            }

            return CheckSchemaVersion(file, source.Name, errors) ? file : null;
        }

        private static bool CheckSchemaVersion(JObject file, string name, List<string> errors)
        {
            if (!file.TryGetValue(BalanceConstants.SchemaVersionKey, StringComparison.Ordinal, out JToken token))
            {
                errors.Add($"{name}: missing key '{BalanceConstants.SchemaVersionKey}'");
                return false;
            }

            bool supported = token.Type == JTokenType.Integer
                && token.Value<long>() == BalanceConstants.SupportedSchemaVersion;
            if (!supported)
            {
                errors.Add($"{name}: {BalanceConstants.SchemaVersionKey} {token} is not supported "
                    + $"(this version of the game reads {BalanceConstants.SupportedSchemaVersion})");
            }

            return supported;
        }

        private static bool Merge(JObject target, JObject changes, string overlayName, string path, List<string> errors)
        {
            bool ok = true;
            foreach (JProperty change in changes.Properties())
            {
                string key = path.Length == 0 ? change.Name : path + "." + change.Name;
                if (path.Length == 0 && change.Name == BalanceConstants.SchemaVersionKey)
                {
                    continue;
                }

                if (!target.TryGetValue(change.Name, StringComparison.Ordinal, out JToken current))
                {
                    errors.Add($"{overlayName}: key '{key}' does not exist in the base file, an overlay can only change an existing key");
                    ok = false;
                }
                else if (current is JObject currentObject && change.Value is JObject changedObject)
                {
                    ok &= Merge(currentObject, changedObject, overlayName, key, errors);
                }
                else
                {
                    current.Replace(change.Value.DeepClone());
                }
            }

            return ok;
        }
    }
}
