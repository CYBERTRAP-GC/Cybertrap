namespace Cybertrap.Content.Balance
{
    /// <summary>The text of one balance file and the name to quote in error messages.</summary>
    public readonly struct BalanceSource
    {
        public BalanceSource(string name, string json)
        {
            Name = name;
            Json = json;
        }

        public string Name { get; }

        public string Json { get; }
    }
}
