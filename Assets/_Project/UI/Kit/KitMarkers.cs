using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>State and severity markers: always an icon and a word, never a color alone.</summary>
    public static class KitMarkers
    {
        public static VisualElement Picto(HostState state)
        {
            VisualElement picto = Kit.Box("kit-picto", KitClass.Picto(state));
            picto.Add(Kit.Icon(KitIconId.State(state)));
            return picto;
        }

        public static VisualElement State(HostState state, string name)
        {
            VisualElement badge = Kit.Box(KitClass.Badge, "kit-badge--state", KitClass.Card);
            badge.Add(Picto(state));
            badge.Add(Kit.Text(name, "kit-badge__text", "kit-semibold"));
            return badge;
        }

        public static VisualElement Severity(AlertSeverity severity, string name) =>
            Tag(name, KitIconId.Severity(severity), KitClass.Severity(severity));

        /// <summary>A short mark in a fixed tint: severity, qualified, backup health.</summary>
        public static VisualElement Tag(string name, string iconId, string tintClass)
        {
            VisualElement badge = Kit.Box(KitClass.Badge, KitClass.FixedTint, tintClass);
            if (iconId != null)
            {
                badge.Add(Kit.Icon(iconId));
            }

            badge.Add(Kit.Text(name, "kit-badge__text", "kit-semibold"));
            return badge;
        }
    }
}
