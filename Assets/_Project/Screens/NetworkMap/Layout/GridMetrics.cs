using System;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>A grid of equal cells: how many columns and rows a number of items needs, and its size.</summary>
    internal readonly struct GridMetrics
    {
        private GridMetrics(int columns, int rows, float cellWidth, float cellHeight, float columnGap, float rowGap)
        {
            Columns = columns;
            Rows = rows;
            CellWidth = cellWidth;
            CellHeight = cellHeight;
            ColumnGap = columnGap;
            RowGap = rowGap;
        }

        public int Columns { get; }
        public int Rows { get; }
        public float CellWidth { get; }
        public float CellHeight { get; }
        public float ColumnGap { get; }
        public float RowGap { get; }

        public float Width => Span(Columns, CellWidth, ColumnGap);
        public float Height => Span(Rows, CellHeight, RowGap);

        /// <summary>An empty grid still keeps the room of one cell, so an empty VLAN stays visible.</summary>
        public static GridMetrics For(int itemCount, int maxColumns, float cellWidth, float cellHeight, float gap)
        {
            return For(itemCount, maxColumns, cellWidth, cellHeight, gap, gap);
        }

        public static GridMetrics For(
            int itemCount, int maxColumns, float cellWidth, float cellHeight, float columnGap, float rowGap)
        {
            int items = Math.Max(itemCount, 1);
            int columns = Math.Min(items, maxColumns);
            int rows = (items + columns - 1) / columns;
            return new GridMetrics(columns, rows, cellWidth, cellHeight, columnGap, rowGap);
        }

        /// <summary>The cell of an item, from the top left corner of the grid.</summary>
        public MapRect Cell(int item)
        {
            int column = item % Columns;
            int row = item / Columns;
            return new MapRect(column * (CellWidth + ColumnGap), row * (CellHeight + RowGap), CellWidth, CellHeight);
        }

        private static float Span(int count, float cell, float gap)
        {
            return count * cell + (count - 1) * gap;
        }
    }
}
