using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;

namespace Cybertrap.UI.Kit
{
    /// <summary>Icon ids of the icon set (T090): the state and severity ones are built from the code enums.</summary>
    public static class KitIconId
    {
        public const string Lock = "status.locked";
        public const string Pause = "control.pause";
        public const string Notification = "banner.notification";

        public static string State(HostState state) => "state." + state.ToString().ToLowerInvariant();

        public static string Severity(AlertSeverity severity) => "severity." + severity.ToString().ToLowerInvariant();
    }
}
