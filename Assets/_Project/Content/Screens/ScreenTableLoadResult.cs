using System.Collections.Generic;
using Cybertrap.Core.Screens;

namespace Cybertrap.Content.Screens
{
    /// <summary>Either a screen table, or the list of what is wrong with the file.</summary>
    public sealed class ScreenTableLoadResult
    {
        private ScreenTableLoadResult(ScreenTable table, IReadOnlyList<string> errors)
        {
            Table = table;
            Errors = errors;
        }

        /// <summary>The table, or null when the file could not be loaded.</summary>
        public ScreenTable Table { get; }

        public IReadOnlyList<string> Errors { get; }

        public bool IsSuccess => Table != null;

        public static ScreenTableLoadResult Success(ScreenTable table)
        {
            return new ScreenTableLoadResult(table, new string[0]);
        }

        public static ScreenTableLoadResult Failure(string error)
        {
            return new ScreenTableLoadResult(null, new[] { error });
        }
    }
}
