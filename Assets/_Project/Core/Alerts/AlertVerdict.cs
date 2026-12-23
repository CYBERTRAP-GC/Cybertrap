namespace Cybertrap.Core.Alerts
{
    /// <summary>What the analyst decided about an alert (US25). The game does not say whether it is right.</summary>
    public enum AlertVerdict
    {
        Unqualified,
        TruePositive,
        FalsePositive,
    }
}
