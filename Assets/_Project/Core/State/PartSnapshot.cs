namespace Cybertrap.Core.State
{
    /// <summary>The captured state of one <see cref="StatePart"/>.</summary>
    public readonly struct PartSnapshot
    {
        public PartSnapshot(string key, object state)
        {
            Key = key;
            State = state;
        }

        public string Key { get; }

        public object State { get; }
    }
}
