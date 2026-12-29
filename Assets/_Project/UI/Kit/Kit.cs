using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>
    /// The basic blocks of the kit: boxes, texts, icons, panels, rows. Texts come in already localized.
    /// Elements get their colors from <see cref="KitPaint"/>.
    /// </summary>
    public static class Kit
    {
        public static VisualElement Box(params string[] classes)
        {
            var box = new VisualElement();
            Add(box, classes);
            return box;
        }

        public static Label Text(string text, params string[] classes)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            Add(label, classes);
            return label;
        }

        public static VisualElement Icon(string id, params string[] classes)
        {
            VisualElement icon = Box(KitClass.Icon, KitClass.IconOf(id));
            icon.pickingMode = PickingMode.Ignore;
            Add(icon, classes);
            return icon;
        }

        /// <summary>A panel with its header; add the content to the returned body.</summary>
        public static VisualElement Panel(string title, out VisualElement body)
        {
            VisualElement panel = Box(KitClass.Panel);
            VisualElement header = Box(KitClass.PanelHeader, KitClass.Divided);
            header.Add(Text(title, "kit-panel__title", KitClass.Muted));
            panel.Add(header);
            body = Box(KitClass.PanelBody);
            panel.Add(body);
            return panel;
        }

        public static VisualElement KeyValue(string key, string value)
        {
            VisualElement line = Box("kit-pair");
            line.Add(Text(key, "kit-pair__key", KitClass.Muted));
            line.Add(Text(value, "kit-pair__value", "kit-data"));
            return line;
        }

        /// <summary>A row of a list. The caller toggles <see cref="KitClass.Selected"/> and repaints.</summary>
        public static VisualElement Row(string title, string detail, string aside)
        {
            VisualElement row = Box(KitClass.Row);
            VisualElement texts = Box("kit-row__texts");
            texts.Add(Text(title, "kit-row__title", "kit-semibold"));
            texts.Add(Text(detail, "kit-row__detail", KitClass.Muted));
            row.Add(texts);
            row.Add(Text(aside, "kit-row__aside", "kit-mono", KitClass.Muted));
            Hoverable(row);
            return row;
        }

        /// <summary>Lights an element under the pointer: for rows that can be clicked.</summary>
        public static void Hoverable(VisualElement element)
        {
            element.AddToClassList("kit-hoverable");
            VisualElement wash = Box(KitClass.Wash);
            wash.pickingMode = PickingMode.Ignore;
            element.Add(wash);
        }

        /// <summary>One clue of an investigation: what it is, and its kind.</summary>
        public static VisualElement Finding(string value, string kind)
        {
            VisualElement line = Box("kit-finding", KitClass.Divided);
            line.Add(Icon("action.true_positive", "kit-finding__check", KitClass.FixedTint));
            line.Add(Text(value, "kit-finding__value", "kit-data"));
            line.Add(Text(kind, "kit-finding__kind", "kit-label", KitClass.Muted));
            return line;
        }

        private static void Add(VisualElement element, string[] classes)
        {
            foreach (string name in classes)
            {
                element.AddToClassList(name);
            }
        }
    }
}
