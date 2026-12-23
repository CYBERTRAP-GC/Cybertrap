using System.Collections.Generic;
using Cybertrap.Core.Commands;

namespace Cybertrap.Content.Screens
{
    /// <summary>The screen table file as written on disk.</summary>
    public sealed class ScreenTableJson
    {
        public int SchemaVersion { get; set; }
        public List<ScreenJson> Screens { get; set; } = new List<ScreenJson>();

        public sealed class ScreenJson
        {
            public string Id { get; set; }
            public string Scene { get; set; }
            public int Key { get; set; }
            public List<ActorRole> Roles { get; set; }
            public int UnlockAct { get; set; }
            public string TextKey { get; set; }
            public string LockedTextKey { get; set; }
        }
    }
}
