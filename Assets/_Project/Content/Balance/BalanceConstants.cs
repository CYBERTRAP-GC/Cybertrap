namespace Cybertrap.Content.Balance
{
    public static class BalanceConstants
    {
        /// <summary>Every balance file (and overlay) states the format version it was written for.</summary>
        public const string SchemaVersionKey = "schemaVersion";

        /// <summary>The version of the balance file format this code reads.</summary>
        public const int SupportedSchemaVersion = 1;
    }
}
