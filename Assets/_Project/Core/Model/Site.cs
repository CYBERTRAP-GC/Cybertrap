namespace Cybertrap.Core.Model
{
    public sealed class Site
    {
        public Site(int index, string id, string nameKey)
        {
            Index = index;
            Id = id;
            NameKey = nameKey;
        }

        public int Index { get; }
        public string Id { get; }

        /// <summary>Localization key of the display name. Technical names are not localized.</summary>
        public string NameKey { get; }
    }
}
