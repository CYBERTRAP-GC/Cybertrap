namespace Cybertrap.Content.Alerts
{
    /// <summary>Names and values of the alert files, as the Cyber Security export writes them.</summary>
    public static class AlertContentConstants
    {
        public const char CatalogSeparator = ';';
        public const string IdColumn = "id";
        public const string TextColumn = "texte";
        public const string SourceColumn = "source";
        public const string SeverityColumn = "gravite";
        public const string TruthColumn = "vrai_faux";
        public const string TruePositive = "true";
        public const string FalsePositive = "false";
        public const int ScriptSchemaVersion = 1;
    }
}
