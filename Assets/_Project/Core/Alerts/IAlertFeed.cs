namespace Cybertrap.Core.Alerts
{
    /// <summary>The read side of the alerts raised so far, oldest first. Screens read it, the simulation writes it.</summary>
    public interface IAlertFeed
    {
        int Count { get; }

        /// <summary>The alert at this position, 0 being the oldest.</summary>
        AlertEntry At(int index);
    }
}
