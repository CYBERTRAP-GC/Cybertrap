using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Soc.View
{
    /// <summary>
    /// The small building blocks of the screen. Sizes and fixed tints come from the style sheet of the
    /// theme (class names), the colours that follow day or crisis come from the palette.
    /// </summary>
    internal static class SocElements
    {
        public static VisualElement Box(string className)
        {
            var box = new VisualElement();
            box.AddToClassList(className);
            return box;
        }

        public static Label Text(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        public static VisualElement Panel(string title, string className, PaletteSet palette)
        {
            VisualElement panel = Box("soc-panel");
            panel.AddToClassList(className);
            panel.style.backgroundColor = palette.Slate;
            SetBorderColor(panel, palette.Rule);
            Label header = Text(title, "soc-panel__title");
            SetBorderColor(header, palette.Rule);
            panel.Add(header);
            return panel;
        }

        public static void SetBorderColor(VisualElement element, Color color)
        {
            element.style.borderTopColor = color;
            element.style.borderRightColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
        }
    }
}
