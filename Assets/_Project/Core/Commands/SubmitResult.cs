namespace Cybertrap.Core.Commands
{
    /// <summary>The answer to a submission, available at once so a screen can react before the command runs.</summary>
    public readonly struct SubmitResult
    {
        private SubmitResult(long sequence, CommandRejection rejection)
        {
            Sequence = sequence;
            Rejection = rejection;
        }

        public bool IsAccepted => Rejection == CommandRejection.None;

        /// <summary>Position of the command in the journal, 0 when it was rejected.</summary>
        public long Sequence { get; }

        public CommandRejection Rejection { get; }

        public static SubmitResult Accepted(long sequence)
        {
            return new SubmitResult(sequence, CommandRejection.None);
        }

        public static SubmitResult Rejected(CommandRejection rejection)
        {
            return new SubmitResult(0, rejection);
        }
    }
}
