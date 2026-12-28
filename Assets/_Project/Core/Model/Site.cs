namespace Cybertrap.Core.Model
{
    public sealed class Site
    {
        public Site(
            int index, string id, string nameKey, int activityWeight, int utcOffsetHours, bool isHeadquarters,
            bool isMarketCritical)
        {
            Index = index;
            Id = id;
            NameKey = nameKey;
            ActivityWeight = activityWeight;
            UtcOffsetHours = utcOffsetHours;
            IsHeadquarters = isHeadquarters;
            IsMarketCritical = isMarketCritical;
        }

        public int Index { get; }
        public string Id { get; }

        /// <summary>Localization key of the display name. Technical names are not localized.</summary>
        public string NameKey { get; }

        /// <summary>Share of the company activity, relative to the other sites.</summary>
        public int ActivityWeight { get; }

        public int UtcOffsetHours { get; }

        /// <summary>Losing it is a defeat. At most one site, none in a version 1 file.</summary>
        public bool IsHeadquarters { get; }

        /// <summary>An interruption here moves the share price more than elsewhere.</summary>
        public bool IsMarketCritical { get; }
    }
}
