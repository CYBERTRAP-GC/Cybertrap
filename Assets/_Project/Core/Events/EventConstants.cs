namespace Cybertrap.Core.Events
{
    public static class EventConstants
    {
        /// <summary>A chain of listeners answering listeners longer than this is taken for a loop.</summary>
        public const int MaxBatchesPerStep = 16;
    }
}
