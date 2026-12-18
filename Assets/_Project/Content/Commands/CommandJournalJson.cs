using System;
using System.Collections.Generic;
using Cybertrap.Core.Commands;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Commands
{
    /// <summary>
    /// Writes the command journal as JSON and reads it back: the format of a save and, later, of
    /// a network message. Reading is strict: a missing or misspelt field is an error, not a default.
    /// </summary>
    public static class CommandJournalJson
    {
        /// <summary>The version of the journal format this code reads and writes.</summary>
        public const int SupportedSchemaVersion = 1;

        private const string SchemaVersionKey = "schemaVersion";
        private const string CommandsKey = "commands";
        private const string SequenceKey = "sequence";
        private const string StepKey = "step";
        private const string RoleKey = "role";
        private const string PlayerIdKey = "playerId";
        private const string TypeKey = "type";
        private const string DurationKey = "durationGameSeconds";
        private const string ArgumentsKey = "arguments";

        private static readonly JsonLoadSettings LoadSettings = new JsonLoadSettings
        {
            DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error,
        };

        private static readonly string[] RecordKeys = { SequenceKey, StepKey, RoleKey, PlayerIdKey, TypeKey, DurationKey, ArgumentsKey };

        public static string Write(IReadOnlyList<CommandRecord> records)
        {
            var commands = new JArray();
            foreach (CommandRecord record in records)
            {
                commands.Add(ToJson(record));
            }

            var root = new JObject
            {
                [SchemaVersionKey] = SupportedSchemaVersion,
                [CommandsKey] = commands,
            };
            return root.ToString(Formatting.Indented);
        }

        public static bool TryRead(string json, out List<CommandRecord> records, out string error)
        {
            records = null;
            JObject root;
            try
            {
                root = JObject.Parse(json ?? string.Empty, LoadSettings);
            }
            catch (JsonException exception)
            {
                error = "invalid JSON: " + exception.Message;
                return false;
            }

            if (!(root[SchemaVersionKey] is JValue version) || version.Type != JTokenType.Integer
                || version.Value<long>() != SupportedSchemaVersion)
            {
                error = $"{SchemaVersionKey} must be {SupportedSchemaVersion}";
                return false;
            }

            if (!(root[CommandsKey] is JArray commands))
            {
                error = $"'{CommandsKey}' must be a list";
                return false;
            }

            var read = new List<CommandRecord>();
            for (int i = 0; i < commands.Count; i++)
            {
                if (!TryReadRecord(commands[i], out CommandRecord record, out string problem))
                {
                    error = $"{CommandsKey}[{i}]: {problem}";
                    return false;
                }

                read.Add(record);
            }

            records = read;
            error = null;
            return true;
        }

        private static JObject ToJson(CommandRecord record)
        {
            var arguments = new JObject();
            foreach (CommandArgument argument in record.Arguments)
            {
                arguments[argument.Key] = argument.Value;
            }

            var json = new JObject
            {
                [SequenceKey] = record.Sequence,
                [StepKey] = record.Step,
                [RoleKey] = record.Actor.Role.ToString(),
                [TypeKey] = record.TypeId,
                [DurationKey] = record.DurationGameSeconds,
                [ArgumentsKey] = arguments,
            };
            if (record.Actor.PlayerId != null)
            {
                json[PlayerIdKey] = record.Actor.PlayerId;
            }

            return json;
        }

        private static bool TryReadRecord(JToken token, out CommandRecord record, out string error)
        {
            record = default;
            if (!(token is JObject entry))
            {
                error = "must be an object";
                return false;
            }

            foreach (JProperty property in entry.Properties())
            {
                if (Array.IndexOf(RecordKeys, property.Name) < 0)
                {
                    error = $"unknown key '{property.Name}'";
                    return false;
                }
            }

            if (!TryReadLong(entry, SequenceKey, out long sequence, out error)
                || !TryReadLong(entry, StepKey, out long step, out error)
                || !TryReadLong(entry, DurationKey, out long duration, out error)
                || !TryReadString(entry, TypeKey, true, out string type, out error)
                || !TryReadString(entry, RoleKey, true, out string roleName, out error)
                || !TryReadString(entry, PlayerIdKey, false, out string playerId, out error)
                || !TryReadRole(roleName, out ActorRole role, out error)
                || !TryReadArguments(entry, out List<CommandArgument> arguments, out error))
            {
                return false;
            }

            if (duration < 0 || duration > int.MaxValue)
            {
                error = $"'{DurationKey}' is out of range";
                return false;
            }

            record = new CommandRecord(sequence, step, new Actor(role, playerId), type, (int)duration, arguments);
            return true;
        }

        private static bool TryReadLong(JObject entry, string key, out long value, out string error)
        {
            value = 0;
            error = null;
            if (entry[key] is JValue token && token.Type == JTokenType.Integer && token.Value<long>() >= 0)
            {
                value = token.Value<long>();
                return true;
            }

            error = $"'{key}' must be a whole number, 0 or more";
            return false;
        }

        private static bool TryReadString(JObject entry, string key, bool required, out string value, out string error)
        {
            value = null;
            error = null;
            if (!entry.TryGetValue(key, out JToken token))
            {
                if (required)
                {
                    error = $"missing key '{key}'";
                }

                return !required;
            }

            if (token.Type != JTokenType.String || ((string)token).Length == 0)
            {
                error = $"'{key}' must be a non-empty text";
                return false;
            }

            value = (string)token;
            return true;
        }

        private static bool TryReadRole(string name, out ActorRole role, out string error)
        {
            error = null;
            // The name must be spelt exactly: Enum.TryParse alone would also accept "3" or "system".
            if (Enum.TryParse(name, false, out role) && role.ToString() == name)
            {
                return true;
            }

            error = $"unknown role '{name}'";
            return false;
        }

        private static bool TryReadArguments(JObject entry, out List<CommandArgument> arguments, out string error)
        {
            arguments = new List<CommandArgument>();
            error = null;
            if (!(entry[ArgumentsKey] is JObject source))
            {
                error = $"'{ArgumentsKey}' must be an object";
                return false;
            }

            foreach (JProperty property in source.Properties())
            {
                if (property.Value.Type != JTokenType.String)
                {
                    error = $"argument '{property.Name}' must be a text";
                    return false;
                }

                arguments.Add(new CommandArgument(property.Name, (string)property.Value));
            }

            return true;
        }
    }
}
