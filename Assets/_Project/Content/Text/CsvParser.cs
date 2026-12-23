using System.Collections.Generic;
using System.Text;

namespace Cybertrap.Content.Text
{
    /// <summary>
    /// Reads separated text, with commas unless told otherwise, as spreadsheets write it (RFC 4180): a field in double quotes may hold
    /// commas, line breaks and doubled quotes. Empty lines are skipped. Each row keeps its line number
    /// so that errors can point at the line to fix.
    /// </summary>
    internal static class CsvParser
    {
        private const char DefaultSeparator = ',';
        private const char ByteOrderMark = '﻿';
        private const char Quote = '"';
        private const char LineFeed = '\n';
        private const char CarriageReturn = '\r';

        public sealed class Row
        {
            public Row(int line, List<string> fields)
            {
                Line = line;
                Fields = fields;
            }

            public int Line { get; }
            public List<string> Fields { get; }
        }

        public static bool TryParse(
            string text, out List<Row> rows, out string error, char separator = DefaultSeparator)
        {
            rows = new List<Row>();
            error = null;
            var state = new State((text ?? string.Empty).TrimStart(ByteOrderMark), separator);
            while (!state.AtEnd)
            {
                int line = state.Line;
                if (!TryReadRow(state, out List<string> fields, out error))
                {
                    return false;
                }

                if (!(fields.Count == 1 && fields[0].Length == 0))
                {
                    rows.Add(new Row(line, fields));
                }
            }

            return true;
        }

        private sealed class State
        {
            private readonly string _text;

            public State(string text, char separator)
            {
                _text = text;
                Separator = separator;
            }

            public char Separator { get; }
            public int Position { get; private set; }
            public int Line { get; private set; } = 1;
            public bool AtEnd => Position >= _text.Length;
            public char Current => _text[Position];
            public bool NextIs(char c) => Position + 1 < _text.Length && _text[Position + 1] == c;

            public void Advance()
            {
                if (Current == LineFeed)
                {
                    Line++;
                }

                Position++;
            }
        }

        private static bool TryReadRow(State state, out List<string> fields, out string error)
        {
            fields = new List<string>();
            var field = new StringBuilder();
            while (true)
            {
                if (!TryReadField(state, field, out error))
                {
                    return false;
                }

                fields.Add(field.ToString());
                field.Clear();
                if (state.AtEnd || !IsSeparator(state))
                {
                    SkipLineEnd(state);
                    return true;
                }
            }
        }

        private static bool IsSeparator(State state)
        {
            bool separator = state.Current == state.Separator;
            if (separator)
            {
                state.Advance();
            }

            return separator;
        }

        private static bool TryReadField(State state, StringBuilder field, out string error)
        {
            error = null;
            if (!state.AtEnd && state.Current == Quote)
            {
                return TryReadQuoted(state, field, out error);
            }

            while (!state.AtEnd && state.Current != state.Separator && state.Current != LineFeed && state.Current != CarriageReturn)
            {
                field.Append(state.Current);
                state.Advance();
            }

            return true;
        }

        private static bool TryReadQuoted(State state, StringBuilder field, out string error)
        {
            int startLine = state.Line;
            state.Advance();
            while (!state.AtEnd)
            {
                if (state.Current == Quote && !state.NextIs(Quote))
                {
                    state.Advance();
                    return EndsField(state, out error);
                }

                if (state.Current == Quote)
                {
                    state.Advance();
                }

                field.Append(state.Current);
                state.Advance();
            }

            error = $"line {startLine}: a quoted field is never closed";
            return false;
        }

        private static bool EndsField(State state, out string error)
        {
            bool ends = state.AtEnd || state.Current == state.Separator || state.Current == LineFeed
                || state.Current == CarriageReturn;
            error = ends ? null : $"line {state.Line}: text after the closing quote of a field";
            return ends;
        }

        private static void SkipLineEnd(State state)
        {
            if (!state.AtEnd && state.Current == CarriageReturn)
            {
                state.Advance();
            }

            if (!state.AtEnd && state.Current == LineFeed)
            {
                state.Advance();
            }
        }
    }
}
