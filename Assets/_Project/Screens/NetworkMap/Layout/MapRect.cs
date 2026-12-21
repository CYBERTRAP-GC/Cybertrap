namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>A rectangle of the map, from its top left corner (see <see cref="MapPoint"/>).</summary>
    public readonly struct MapRect
    {
        public MapRect(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public float X { get; }
        public float Y { get; }
        public float Width { get; }
        public float Height { get; }

        public float Right => X + Width;
        public float Bottom => Y + Height;
        public MapPoint Center => new MapPoint(X + Width / 2f, Y + Height / 2f);
        public MapPoint TopCenter => new MapPoint(X + Width / 2f, Y);
        public MapPoint BottomCenter => new MapPoint(X + Width / 2f, Bottom);

        public MapRect Offset(float dx, float dy)
        {
            return new MapRect(X + dx, Y + dy, Width, Height);
        }

        public bool Contains(MapRect other)
        {
            return other.X >= X && other.Y >= Y && other.Right <= Right && other.Bottom <= Bottom;
        }

        /// <summary>True when the two rectangles share some area. Touching edges do not count.</summary>
        public bool Overlaps(MapRect other)
        {
            return X < other.Right && other.X < Right && Y < other.Bottom && other.Y < Bottom;
        }

        public override string ToString()
        {
            return $"[{X}, {Y}, {Width} x {Height}]";
        }
    }
}
