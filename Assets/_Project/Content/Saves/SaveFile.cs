using Newtonsoft.Json.Linq;

namespace Cybertrap.Content.Saves
{
    /// <summary>The root of a save, without its version.</summary>
    internal sealed class SaveFile
    {
        public string Seed { get; set; }

        public string RandomState { get; set; }

        public SavedClock Clock { get; set; }

        public long NextSequence { get; set; }

        public JObject Journal { get; set; }

        public JObject Parts { get; set; }
    }
}
