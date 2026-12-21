using System;
using System.Collections.Generic;
using Cybertrap.Core.Text;

namespace Cybertrap.Content.Text
{
    /// <summary>
    /// Reads the text table file (decision D7): a CSV file with a header row, the key in the first
    /// column and one column per language, named by its code (<c>key,fr</c>). It reports every problem
    /// of the file at once, with its line, and gives no table when there is one.
    /// </summary>
    public static class TextTableCsvReader
    {
        public static TextTableLoadResult Read(string csv, string language)
        {
            if (!CsvParser.TryParse(csv, out List<CsvParser.Row> rows, out string parseError))
            {
                return TextTableLoadResult.Failure(new[] { parseError });
            }

            var errors = new List<string>();
            int column = FindLanguageColumn(rows, language, errors);
            if (column < 0)
            {
                return TextTableLoadResult.Failure(errors);
            }

            Dictionary<string, string> texts = ReadRows(rows, column, errors);
            return errors.Count > 0
                ? TextTableLoadResult.Failure(errors)
                : TextTableLoadResult.Success(new TextTable(texts));
        }

        private static int FindLanguageColumn(List<CsvParser.Row> rows, string language, List<string> errors)
        {
            if (rows.Count == 0 || rows[0].Fields[0] != TextFileConstants.KeyColumn)
            {
                errors.Add($"line 1: the header must start with '{TextFileConstants.KeyColumn}'");
                return -1;
            }

            int column = rows[0].Fields.IndexOf(language);
            if (column < 1)
            {
                errors.Add($"line {rows[0].Line}: no column for the language '{language}'");
            }

            return column;
        }

        private static Dictionary<string, string> ReadRows(List<CsvParser.Row> rows, int column, List<string> errors)
        {
            int width = rows[0].Fields.Count;
            var texts = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int i = 1; i < rows.Count; i++)
            {
                CsvParser.Row row = rows[i];
                if (row.Fields.Count != width)
                {
                    errors.Add($"line {row.Line}: {row.Fields.Count} columns instead of {width}");
                    continue;
                }

                AddText(row, row.Fields[0].Trim(), row.Fields[column], texts, errors);
            }

            return texts;
        }

        private static void AddText(
            CsvParser.Row row, string key, string text, Dictionary<string, string> texts, List<string> errors)
        {
            if (key.Length == 0)
            {
                errors.Add($"line {row.Line}: the key is empty");
            }
            else if (text.Length == 0)
            {
                errors.Add($"line {row.Line}: '{key}' has no text");
            }
            else if (texts.ContainsKey(key))
            {
                errors.Add($"line {row.Line}: '{key}' is already defined");
            }
            else
            {
                texts.Add(key, text);
            }
        }
    }
}
