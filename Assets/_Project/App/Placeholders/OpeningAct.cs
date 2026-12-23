using Cybertrap.Core.Acts;

namespace Cybertrap.App.Placeholders
{
    /// <summary>Stands for the act sequencer until it exists (T047): the game stays in its first act.</summary>
    internal sealed class OpeningAct : IActProgress
    {
        public int CurrentAct => ActNumbers.First;
    }
}
