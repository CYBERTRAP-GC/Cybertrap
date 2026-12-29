using System;
using System.Collections.Generic;
using System.Globalization;
using Cybertrap.Content.Commands;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.State;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Saves
{
    /// <summary>
    /// The save format: a game snapshot as JSON, also what is sent to a player who joins. Reading is
    /// strict, a save with a missing or unknown field is refused. The 64-bit numbers of the random
    /// generator are written as text, so that no reader rounds them.
    /// </summary>
    public static class GameSnapshotJson
    {
        /// <summary>The version of the save format this code reads and writes.</summary>
        public const int SupportedSchemaVersion = 1;

        private const string SchemaVersionKey = "schemaVersion";

        private static readonly JsonSerializer Serializer = JsonSerializer.Create(new JsonSerializerSettings
        {
            ContractResolver = new EveryFieldRequired(),
            MissingMemberHandling = MissingMemberHandling.Error,
            Converters = { new StringEnumConverter { AllowIntegerValues = false } },
        });

        public static string Write(GameSnapshot snapshot)
        {
            var parts = new JObject();
            foreach (PartSnapshot part in snapshot.Parts)
            {
                parts[part.Key] = JObject.FromObject(part.State, Serializer);
            }

            var file = new SaveFile
            {
                Seed = snapshot.Seed.ToString(CultureInfo.InvariantCulture),
                RandomState = snapshot.RandomState.ToString(CultureInfo.InvariantCulture),
                Clock = SavedClock.From(snapshot.Clock),
                NextSequence = snapshot.NextSequence,
                Journal = JObject.Parse(CommandJournalJson.Write(snapshot.Journal)),
                Parts = parts,
            };
            JObject root = JObject.FromObject(file, Serializer);
            root.AddFirst(new JProperty(SchemaVersionKey, SupportedSchemaVersion));
            return root.ToString(Formatting.None);
        }

        /// <param name="parts">The parts of the game that loads: they say which type each state has.</param>
        public static bool TryRead(
            string json, IReadOnlyList<StatePart> parts, out GameSnapshot snapshot, out string error)
        {
            snapshot = null;
            try
            {
                JObject root = JObject.Parse(json ?? string.Empty);
                if (!(root[SchemaVersionKey] is JValue version) || version.Type != JTokenType.Integer
                    || version.Value<long>() != SupportedSchemaVersion)
                {
                    error = $"{SchemaVersionKey} must be {SupportedSchemaVersion}";
                    return false;
                }

                root.Remove(SchemaVersionKey);
                return TryRead(root.ToObject<SaveFile>(Serializer), parts, out snapshot, out error);
            }
            catch (JsonException exception)
            {
                error = "not a save: " + exception.Message;
                return false;
            }
        }

        private static bool TryRead(
            SaveFile file, IReadOnlyList<StatePart> parts, out GameSnapshot snapshot, out string error)
        {
            snapshot = null;
            if (!ulong.TryParse(file.Seed, NumberStyles.None, CultureInfo.InvariantCulture, out ulong seed)
                || !ulong.TryParse(file.RandomState, NumberStyles.None, CultureInfo.InvariantCulture, out ulong random))
            {
                error = "the seed and the random state must be whole numbers";
                return false;
            }

            if (!CommandJournalJson.TryRead(file.Journal.ToString(), out List<CommandRecord> journal, out error)
                || !TryReadParts(file.Parts, parts, out List<PartSnapshot> states, out error))
            {
                return false;
            }

            snapshot = new GameSnapshot(seed, file.Clock.ToState(), random, file.NextSequence, journal, states);
            return true;
        }

        private static bool TryReadParts(
            JObject saved, IReadOnlyList<StatePart> parts, out List<PartSnapshot> states, out string error)
        {
            states = new List<PartSnapshot>();
            error = null;
            foreach (JProperty property in saved.Properties())
            {
                StatePart part = Find(parts, property.Name);
                if (part == null || !(property.Value is JObject value))
                {
                    error = $"unexpected state part '{property.Name}'";
                    return false;
                }

                states.Add(new PartSnapshot(part.Key, value.ToObject(part.StateType, Serializer)));
            }

            return true;
        }

        private static StatePart Find(IReadOnlyList<StatePart> parts, string key)
        {
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i].Key == key)
                {
                    return parts[i];
                }
            }

            return null;
        }
    }
}
