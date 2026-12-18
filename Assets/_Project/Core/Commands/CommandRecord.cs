using System.Collections.Generic;

namespace Cybertrap.Core.Commands
{
    /// <summary>
    /// A command that ran, in a form that can be saved and sent: who, when (in simulation steps) and
    /// what. The journal is a list of these. Replaying a game from its seed means re-running the
    /// records in order, each before the step that follows its Step.
    /// </summary>
    public readonly struct CommandRecord
    {
        public CommandRecord(
            long sequence,
            long step,
            Actor actor,
            string typeId,
            int durationGameSeconds,
            IReadOnlyList<CommandArgument> arguments)
        {
            Sequence = sequence;
            Step = step;
            Actor = actor;
            TypeId = typeId;
            DurationGameSeconds = durationGameSeconds;
            Arguments = arguments;
        }

        /// <summary>1 for the first command ever accepted, then +1: the order of execution.</summary>
        public long Sequence { get; }

        /// <summary>Simulation steps completed when the command ran, so it ran between this step and the next.</summary>
        public long Step { get; }

        public Actor Actor { get; }

        public string TypeId { get; }

        public int DurationGameSeconds { get; }

        public IReadOnlyList<CommandArgument> Arguments { get; }
    }
}
