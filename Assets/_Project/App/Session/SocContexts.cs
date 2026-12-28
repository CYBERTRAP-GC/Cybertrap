using Cybertrap.Core.Commands;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.Session;

namespace Cybertrap.App.Session
{
    /// <summary>What the SOC screen reads of a session. The screens never see the session itself.</summary>
    internal static class SocContexts
    {
        public static SocContext Of(GameSession session, TextTable texts, Actor actor)
        {
            return new SocContext
            {
                Alerts = session.Alerts,
                Catalog = session.Catalog,
                Model = session.Model,
                Hosts = session.Hosts,
                Events = session.Events,
                Texts = texts,
                Commands = session.Commands,
                Actor = actor,
                StepsPerGameSecond = session.Clock.Settings.StepsPerGameSecond,
            };
        }
    }
}
