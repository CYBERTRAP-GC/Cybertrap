namespace Cybertrap.Core.Propagation
{
    /// <summary>A delay drawn between two bounds, both included, in game seconds.</summary>
    public readonly struct DelayRange
    {
        public DelayRange(int min, int max)
        {
            Min = min;
            Max = max;
        }

        public int Min { get; }

        public int Max { get; }
    }
}
