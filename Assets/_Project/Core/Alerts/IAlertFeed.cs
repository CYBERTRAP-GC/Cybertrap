namespace Cybertrap.Core.Alerts
{
    /// <summary>The read side of the alerts raised so far, oldest first. Screens read it, the simulation writes it.</summary>
    public interface IAlertFeed
    {
        int Count { get; }

        /// <summary>
        /// Goes up each time the feed changes: an alert raised or a verdict given. Screens compare it,
        /// because a verdict given while the clock is paused sends no event until the next step.
        /// </summary>
        int Revision { get; }

        /// <summary>The alert at this position, 0 being the oldest.</summary>
        AlertEntry At(int index);

        /// <param name="number">The number of the alert, 1 being the oldest.</param>
        AlertVerdict VerdictOf(int number);
    }
}
