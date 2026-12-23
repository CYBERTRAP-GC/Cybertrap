namespace Cybertrap.Core.Acts
{
    /// <summary>Which act of the scenario is running. The act sequencer implements it (T047).</summary>
    public interface IActProgress
    {
        /// <summary>From <see cref="ActNumbers.First"/> to <see cref="ActNumbers.Last"/>.</summary>
        int CurrentAct { get; }
    }
}
