using Cybertrap.Core.Acts;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Screens;

namespace Cybertrap.Tests.EditMode.Screens
{
    /// <summary>A small screen table: two screens open from the start and one locked until act 3.</summary>
    internal static class ScreenSample
    {
        public static ScreenDefinition Floors()
        {
            return Screen("floors", 1, 1, ActorRole.SystemsAdmin);
        }

        public static ScreenDefinition Soc()
        {
            return Screen("soc", 3, 1, ActorRole.SocAnalyst);
        }

        public static ScreenDefinition CrisisCell()
        {
            return Screen("crisis_cell", 4, 3, ActorRole.CrisisLead, ActorRole.CommunicationLead);
        }

        public static ScreenDefinition Screen(string id, int key, int unlockAct, params ActorRole[] roles)
        {
            return new ScreenDefinition(id, "Screen_" + id, key, roles, unlockAct, "screen." + id, "screen." + id + ".locked");
        }

        public sealed class Acts : IActProgress
        {
            public int CurrentAct { get; set; } = ActNumbers.First;
        }
    }
}
