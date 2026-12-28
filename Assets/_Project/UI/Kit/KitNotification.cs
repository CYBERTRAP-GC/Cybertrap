using System;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>A clickable notification: it takes the player to what it is about.</summary>
    public static class KitNotification
    {
        /// <param name="tintClass">A severity tint, see <see cref="KitClass.Severity"/>.</param>
        public static Button Toast(string title, string detail, string iconId, string tintClass, Action clicked)
        {
            var toast = new Button(clicked);
            toast.AddToClassList(KitClass.Button);
            toast.AddToClassList(KitClass.Secondary);
            toast.AddToClassList("kit-toast");
            KitControls.Decorate(toast);
            toast.Add(Kit.Box("kit-toast__edge", KitClass.Bar));
            VisualElement mark = Kit.Box("kit-toast__mark", KitClass.FixedTint, tintClass);
            mark.Add(Kit.Icon(iconId));
            toast.Add(mark);
            VisualElement texts = Kit.Box("kit-toast__texts");
            texts.Add(Kit.Text(title, "kit-toast__title", "kit-semibold"));
            texts.Add(Kit.Text(detail, "kit-toast__detail", KitClass.Muted));
            toast.Add(texts);
            return toast;
        }
    }
}
