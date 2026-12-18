namespace Cybertrap.Core.Commands
{
    /// <summary>One named argument of a command, as text, so any format (JSON, a network message) can carry it.</summary>
    public readonly struct CommandArgument
    {
        public CommandArgument(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public string Key { get; }

        public string Value { get; }
    }
}
