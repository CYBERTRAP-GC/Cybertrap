using System.Collections.Generic;
using Cybertrap.Core.Text;

namespace Cybertrap.Content.Text
{
    /// <summary>Either a text table, or the list of what is wrong with the file.</summary>
    public sealed class TextTableLoadResult
    {
        private TextTableLoadResult(TextTable table, IReadOnlyList<string> errors)
        {
            Table = table;
            Errors = errors;
        }

        /// <summary>The table, or null when the file could not be read.</summary>
        public TextTable Table { get; }

        public IReadOnlyList<string> Errors { get; }

        public bool IsSuccess => Table != null;

        public static TextTableLoadResult Success(TextTable table)
        {
            return new TextTableLoadResult(table, new string[0]);
        }

        public static TextTableLoadResult Failure(IReadOnlyList<string> errors)
        {
            return new TextTableLoadResult(null, errors);
        }
    }
}
