using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Balance
{
    /// <summary>
    /// Typed, strict reads of the keys of one balance object. A missing key or a value of the wrong
    /// type is an error naming the file and the key (never a silent default), and a key nobody read
    /// is reported as unknown: a typo in a data file must fail, not be ignored. Whether a value is in
    /// range is checked by the settings type, which owns the bounds.
    /// </summary>
    internal sealed class BalanceObject
    {
        private readonly JObject _source;
        private readonly string _fileName;
        private readonly List<string> _errors;
        private readonly HashSet<string> _readKeys = new HashSet<string> { BalanceConstants.SchemaVersionKey };

        public BalanceObject(JObject source, string fileName, List<string> errors)
        {
            _source = source;
            _fileName = fileName;
            _errors = errors;
        }

        public int ReadInt(string key)
        {
            if (!TryGet(key, out JToken token))
            {
                return 0;
            }

            if (token.Type == JTokenType.Integer && ((JValue)token).Value is long value
                && value >= int.MinValue && value <= int.MaxValue)
            {
                return (int)value;
            }

            Error(key, "must be a whole number that fits in 32 bits, found " + Describe(token));
            return 0;
        }

        public double ReadNumber(string key)
        {
            return TryGet(key, out JToken token) ? ToNumber(token, key) : 0;
        }

        public double[] ReadNumberList(string key)
        {
            if (!TryGet(key, out JToken token))
            {
                return new double[0];
            }

            if (!(token is JArray array))
            {
                Error(key, "must be a list of numbers, found " + Describe(token));
                return new double[0];
            }

            var values = new double[array.Count];
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = ToNumber(array[i], $"{key}[{i}]");
            }

            return values;
        }

        /// <summary>Call once every key has been read.</summary>
        public void ReportUnknownKeys()
        {
            foreach (JProperty property in _source.Properties())
            {
                if (!_readKeys.Contains(property.Name))
                {
                    Error(property.Name, "unknown key");
                }
            }
        }

        private double ToNumber(JToken token, string key)
        {
            if (token.Type == JTokenType.Integer || token.Type == JTokenType.Float)
            {
                return token.Value<double>();
            }

            Error(key, "must be a number, found " + Describe(token));
            return 0;
        }

        private bool TryGet(string key, out JToken token)
        {
            _readKeys.Add(key);
            if (_source.TryGetValue(key, StringComparison.Ordinal, out token))
            {
                return true;
            }

            Error(key, "missing key");
            return false;
        }

        private void Error(string key, string message)
        {
            _errors.Add($"{_fileName}: key '{key}': {message}");
        }

        private static string Describe(JToken token)
        {
            return token.Type == JTokenType.Null ? "null" : $"{token.Type.ToString().ToLowerInvariant()} {token}";
        }
    }
}
