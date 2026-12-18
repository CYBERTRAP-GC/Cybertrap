using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cybertrap.Core.Commands
{
    /// <summary>
    /// The arguments of a command, written and read as named text values. This is the whole
    /// serialization contract of a command: a command writes its arguments here, and a factory
    /// rebuilds it from them. Numbers use the invariant culture so a save loads on any machine.
    /// </summary>
    public sealed class CommandArguments
    {
        private readonly List<CommandArgument> _entries = new List<CommandArgument>();

        public CommandArguments()
        {
        }

        public CommandArguments(IEnumerable<CommandArgument> entries)
        {
            foreach (CommandArgument entry in entries)
            {
                Add(entry.Key, entry.Value);
            }
        }

        /// <summary>The arguments in the order they were written.</summary>
        public IReadOnlyList<CommandArgument> Entries => _entries;

        public CommandArguments Add(string key, string value)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("an argument needs a name", nameof(key));
            }

            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (IndexOf(key) >= 0)
            {
                throw new ArgumentException($"argument '{key}' is written twice", nameof(key));
            }

            _entries.Add(new CommandArgument(key, value));
            return this;
        }

        public CommandArguments Add(string key, int value)
        {
            return Add(key, value.ToString(CultureInfo.InvariantCulture));
        }

        public string GetString(string key)
        {
            int index = IndexOf(key);
            if (index < 0)
            {
                throw new ArgumentException($"missing argument '{key}'", nameof(key));
            }

            return _entries[index].Value;
        }

        public int GetInt(string key)
        {
            string text = GetString(key);
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                throw new ArgumentException($"argument '{key}' is not a whole number: '{text}'", nameof(key));
            }

            return value;
        }

        private int IndexOf(string key)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].Key == key)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
