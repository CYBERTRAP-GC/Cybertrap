using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>A veil over its parent with a window in the middle: lock, confirmation, pause.</summary>
    public static class KitWindows
    {
        public static VisualElement Lock(string title, string note) =>
            Window(KitIconId.Lock, title, note, out _);

        /// <summary>An action that costs something: the cost is shown before it is confirmed.</summary>
        public static VisualElement Confirm(string title, string body, string costName, string cost,
            IReadOnlyList<Button> actions)
        {
            VisualElement veil = Window(null, title, body, out VisualElement window);
            VisualElement line = Kit.Box("kit-window__cost", KitClass.Value);
            line.Add(Kit.Text(costName, "kit-window__cost-name"));
            line.Add(Kit.Text(cost, "kit-window__cost-value", "kit-mono-semibold"));
            window.Add(line);
            window.Add(Actions(actions));
            return veil;
        }

        public static VisualElement Pause(string title, string note, string resume, Action resumed)
        {
            VisualElement veil = Window(KitIconId.Pause, title, note, out VisualElement window);
            window.Add(Actions(new[] { KitControls.Button(resume, KitButtonKind.Primary, resumed) }));
            return veil;
        }

        private static VisualElement Window(string iconId, string title, string note, out VisualElement window)
        {
            var layer = Kit.Box("kit-modal");
            VisualElement veil = Kit.Box(KitClass.Veil);
            window = Kit.Box(KitClass.Window);
            if (iconId != null)
            {
                window.Add(Kit.Icon(iconId, "kit-window__icon"));
            }

            window.Add(Kit.Text(title, "kit-window__title", "kit-semibold"));
            window.Add(Kit.Text(note, "kit-window__note"));
            layer.Add(veil);
            layer.Add(window);
            return layer;
        }

        private static VisualElement Actions(IReadOnlyList<Button> buttons)
        {
            VisualElement row = Kit.Box("kit-window__actions");
            foreach (Button button in buttons)
            {
                row.Add(button);
            }

            return row;
        }
    }
}
