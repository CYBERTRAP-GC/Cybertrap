namespace Cybertrap.UI.Shell
{
    /// <summary>The keys of the text table that the shared interface asks for.</summary>
    public static class ShellTextKeys
    {
        public const string Company = "banner.company";
        public const string PriceCaption = "banner.caption";
        public const string Price = "banner.price";
        public const string PriceUnknown = "banner.price.unknown";
        public const string ChangeUp = "banner.change.up";
        public const string ChangeDown = "banner.change.down";
        public const string ChangeFlat = "banner.change.flat";
        public const string Act = "banner.act";
        public const string ClockCaption = "banner.clock";
        public const string Pause = "banner.pause";
        public const string Resume = "banner.resume";
        public const string DecimalSeparator = "format.decimal_separator";
        public const string EmptyScreen = "screen.empty";
        public const string GameSaved = "save.done";
        public const string GameNotSaved = "save.failed";
        public const string GameLoaded = "load.done";
        public const string GameNotLoaded = "load.failed";

        public const string TeamJoined = "team.joined";
        public const string TeamLost = "team.lost";
        public const string TeamFailed = "team.failed";
        public const string PlayerJoined = "team.player.joined";
        public const string PlayerLeft = "team.player.left";

        private const string ActNamePrefix = "act.";

        public static string ActName(int act)
        {
            return ActNamePrefix + act;
        }
    }
}
