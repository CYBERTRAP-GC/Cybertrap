using System;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>A grid of equal cells: how many columns and rows a number of items needs, and its size.</summary>
    internal readonly struct GridMetrics
    {
        private GridMetrics(int columns, int rows, float cellWidth, float cellHeight, float gap)
        {
            Columns = columns;
            Rows = rows;
            CellWidth = cellWidth;
            CellHeight = cellHeight;
            Gap = gap;
        }

        public int Columns { get; }
        public int Rows { get; }
        public float CellWidth { get; }
        public float CellHeight { get; }
        public float Gap { get; }

        public float Width => Span(Columns, CellWidth);
        public float Height => Span(Rows, CellHeight);

        /// <summary>An empty grid still keeps the room of one cell, so an empty VLAN stays visible.</summary>
        public static GridMetrics For(int itemCount, int maxColumns, float cellWidth, float cellHeight, float gap)
        {
            int items = Math.Max(itemCount, 1);
            int columns = Math.Min(items, maxColumns);
            int rows = (items + columns - 1) / columns;
            return new GridMetrics(columns, rows, cellWidth, cellHeight, gap);
        }

        /// <summary>The cell of an item, from the top left corner of the grid.</summary>
        public MapRect Cell(int item)
        {
            int column = item % Columns;
            int row = item / Columns;
            return new MapRect(column * (CellWidth + Gap), row * (CellHeight + Gap), CellWidth, CellHeight);
        }

        private float Span(int count, float cell)
        {
            return count * cell + (count - 1) * Gap;
        }
    }
}
