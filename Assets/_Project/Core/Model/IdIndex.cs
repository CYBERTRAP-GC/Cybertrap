using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    /// <summary>
    /// Maps the string ids of the data files to integer indexes, in declaration order. The same file
    /// always gives the same indexes, which the simulation relies on for reproducible games.
    /// </summary>
    public sealed class IdIndex
    {
        private readonly Dictionary<string, int> _indexById = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<string> _ids = new List<string>();

        public int Count => _ids.Count;

        /// <summary>Adds an id. When it is already there, returns false and gives the existing index.</summary>
        public bool TryAdd(string id, out int index)
        {
            if (_indexById.TryGetValue(id, out index))
            {
                return false;
            }

            index = _ids.Count;
            _indexById.Add(id, index);
            _ids.Add(id);
            return true;
        }

        public int Add(string id)
        {
            if (!TryAdd(id, out int index))
            {
                throw new ArgumentException($"Duplicate id '{id}'.", nameof(id));
            }

            return index;
        }

        public bool TryGetIndex(string id, out int index)
        {
            return _indexById.TryGetValue(id, out index);
        }

        public int IndexOf(string id)
        {
            if (!_indexById.TryGetValue(id, out int index))
            {
                throw new KeyNotFoundException($"Unknown id '{id}'.");
            }

            return index;
        }

        public string IdAt(int index)
        {
            return _ids[index];
        }
    }
}
