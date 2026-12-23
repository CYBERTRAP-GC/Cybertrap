using System;
using System.Collections.Generic;
using Cybertrap.Content.Text;
using Cybertrap.Core.Alerts;

namespace Cybertrap.Content.Alerts
{
    /// <summary>
    /// Reads the alert catalog, in the format of the Cyber Security export: a semicolon separated file
    /// with a header row. Columns are found by name and the ones the game does not use are ignored.
    /// It reports every problem at once, with its line, and gives no catalog when there is one.
    /// </summary>
    public static class AlertCatalogCsvReader
    {
        private static readonly string[] RequiredColumns =
        {
            AlertContentConstants.IdColumn, AlertContentConstants.TextColumn, AlertContentConstants.SourceColumn,
            AlertContentConstants.SeverityColumn, AlertContentConstants.TruthColumn,
        };

        public static AlertLoadResult<AlertCatalog> Read(string csv)
        {
            if (!CsvParser.TryParse(csv, out List<CsvParser.Row> rows, out string parseError,
                    AlertContentConstants.CatalogSeparator))
            {
                return AlertLoadResult<AlertCatalog>.Failure(new[] { parseError });
            }

            var errors = new List<string>();
            Dictionary<string, int> columns = FindColumns(rows, errors);
            if (errors.Count > 0)
            {
                return AlertLoadResult<AlertCatalog>.Failure(errors);
            }

            List<AlertDefinition> alerts = ReadRows(rows, columns, errors);
            return errors.Count > 0
                ? AlertLoadResult<AlertCatalog>.Failure(errors)
                : AlertLoadResult<AlertCatalog>.Success(new AlertCatalog(alerts));
        }

        private static Dictionary<string, int> FindColumns(List<CsvParser.Row> rows, List<string> errors)
        {
            var columns = new Dictionary<string, int>(StringComparer.Ordinal);
            List<string> header = rows.Count == 0 ? new List<string>() : rows[0].Fields;
            for (int i = 0; i < header.Count; i++)
            {
                columns[header[i].Trim()] = i;
            }

            foreach (string name in RequiredColumns)
            {
                if (!columns.ContainsKey(name))
                {
                    errors.Add($"line 1: the column '{name}' is missing");
                }
            }

            return columns;
        }

        private static List<AlertDefinition> ReadRows(
            List<CsvParser.Row> rows, Dictionary<string, int> columns, List<string> errors)
        {
            var alerts = new List<AlertDefinition>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 1; i < rows.Count; i++)
            {
                CsvParser.Row row = rows[i];
                if (row.Fields.Count != rows[0].Fields.Count)
                {
                    errors.Add($"line {row.Line}: {row.Fields.Count} columns instead of {rows[0].Fields.Count}");
                    continue;
                }

                AlertDefinition alert = ReadRow(row, columns, errors);
                if (alert == null)
                {
                    continue;
                }

                if (ids.Add(alert.Id))
                {
                    alerts.Add(alert);
                }
                else
                {
                    errors.Add($"line {row.Line}: '{alert.Id}' is already defined");
                }
            }

            return alerts;
        }

        private static AlertDefinition ReadRow(CsvParser.Row row, Dictionary<string, int> columns, List<string> errors)
        {
            int before = errors.Count;
            string Field(string column) => row.Fields[columns[column]].Trim();

            string id = Field(AlertContentConstants.IdColumn);
            string text = Field(AlertContentConstants.TextColumn);
            Require(row, AlertContentConstants.IdColumn, id, errors);
            Require(row, AlertContentConstants.TextColumn, text, errors);
            AlertSeverity severity = ReadSeverity(row, Field(AlertContentConstants.SeverityColumn), errors);
            bool isTrue = ReadTruth(row, Field(AlertContentConstants.TruthColumn), errors);
            return errors.Count > before
                ? null
                : new AlertDefinition(id, text, Field(AlertContentConstants.SourceColumn), severity, isTrue);
        }

        private static void Require(CsvParser.Row row, string column, string value, List<string> errors)
        {
            if (value.Length == 0)
            {
                errors.Add($"line {row.Line}: '{column}' is empty");
            }
        }

        private static AlertSeverity ReadSeverity(CsvParser.Row row, string value, List<string> errors)
        {
            foreach (AlertSeverity severity in (AlertSeverity[])Enum.GetValues(typeof(AlertSeverity)))
            {
                if (string.Equals(severity.ToString(), value, StringComparison.OrdinalIgnoreCase))
                {
                    return severity;
                }
            }

            errors.Add($"line {row.Line}: unknown severity '{value}'");
            return AlertSeverity.Info;
        }

        private static bool ReadTruth(CsvParser.Row row, string value, List<string> errors)
        {
            if (value != AlertContentConstants.TruePositive && value != AlertContentConstants.FalsePositive)
            {
                errors.Add($"line {row.Line}: '{AlertContentConstants.TruthColumn}' must be " +
                    $"'{AlertContentConstants.TruePositive}' or '{AlertContentConstants.FalsePositive}'");
            }

            return value == AlertContentConstants.TruePositive;
        }
    }
}
