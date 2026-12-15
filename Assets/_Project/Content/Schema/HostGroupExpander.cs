using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cybertrap.Content.Schema
{
    /// <summary>
    /// Turns a host group into the names of its hosts. There is no randomness: the same group always
    /// gives the same names in the same order.
    /// </summary>
    public static class HostGroupExpander
    {
        /// <exception cref="System.FormatException">The name pattern is not a valid format string.</exception>
        public static List<string> ExpandNames(ItModelJson.HostGroupJson group)
        {
            var names = new List<string>(Math.Max(group.Count, 0));
            for (int i = 0; i < group.Count; i++)
            {
                int number = group.StartIndex + i;
                names.Add(string.Format(CultureInfo.InvariantCulture, group.NamePattern, number));
            }

            return names;
        }
    }
}
