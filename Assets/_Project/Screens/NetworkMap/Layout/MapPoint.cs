namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// A point of the map, in map units. The map space has its origin at the top left and Y grows
    /// downwards, like a page: the view flips it into the world, where Y grows upwards.
    /// </summary>
    public readonly struct MapPoint
    {
        public MapPoint(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }
        public float Y { get; }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
