using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cybertrap.Core.Text
{
    /// <summary>
    /// The texts shown to the player, by key, in one language (decision D7). Code never holds a player
    /// text: it asks the table for a key. A missing key shows up on screen as the key itself between
    /// markers, so it is seen in a playtest instead of failing silently.
    /// </summary>
    public sealed class TextTable
    {
        private readonly Dictionary<string, string> _texts;

        public TextTable(IReadOnlyDictionary<string, string> texts)
        {
            if (texts == null)
            {
                throw new ArgumentNullException(nameof(texts));
            }

            _texts = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> entry in texts)
            {
                _texts.Add(entry.Key, entry.Value);
            }
        }

        public int Count => _texts.Count;

        public bool Contains(string key)
        {
            return key != null && _texts.ContainsKey(key);
        }

        public string Get(string key)
        {
            return key != null && _texts.TryGetValue(key, out string text) ? text : Missing(key);
        }

        /// <summary>
        /// The text of the key with its {0}, {1}... placeholders filled, the same on every machine. A text
        /// with an unmatched brace or more placeholders than arguments throws an error that names the key,
        /// so a translator knows which line to fix.
        /// </summary>
        public string Format(string key, params object[] args)
        {
            string text = Get(key);
            try
            {
                return string.Format(CultureInfo.InvariantCulture, text, args);
            }
            catch (FormatException error)
            {
                int count = args == null ? 0 : args.Length;
                throw new FormatException(
                    $"The text of '{key}' cannot be filled with {count} value(s): \"{text}\"", error);
            }
        }

        private static string Missing(string key)
        {
            return TextConstants.MissingKeyOpen + key + TextConstants.MissingKeyClose;
        }
    }
}
