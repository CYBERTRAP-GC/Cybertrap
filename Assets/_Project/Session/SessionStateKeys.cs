namespace Cybertrap.Session
{
    /// <summary>The names the parts of a game have in a save. Changing one breaks the older saves.</summary>
    public static class SessionStateKeys
    {
        public const string Hosts = "hosts";
        public const string Alerts = "alerts";
        public const string Suspicion = "suspicion";
        public const string Scenario = "scenario";
        public const string Compromise = "compromise";
        public const string Links = "links";
        public const string Stock = "stock";
    }
}
