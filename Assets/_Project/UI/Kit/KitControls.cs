using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    public enum KitButtonKind
    {
        Primary,
        Secondary,
        Danger,
        Discreet,
    }

    /// <summary>Buttons and fields. Hover, pressed, focus and disabled looks are in Kit.uss.</summary>
    public static class KitControls
    {
        public static Button Button(string text, KitButtonKind kind, Action clicked, string iconId = null)
        {
            var button = new Button(clicked);
            button.AddToClassList(KitClass.Button);
            button.AddToClassList(ClassOf(kind));
            Decorate(button);
            if (iconId != null)
            {
                button.Add(Kit.Icon(iconId, "kit-button__icon"));
            }

            if (text != null)
            {
                button.Add(Kit.Text(text, "kit-button__text", "kit-semibold"));
            }

            return button;
        }

        public static TextField Field(string value)
        {
            var field = new TextField { value = value };
            field.AddToClassList(KitClass.Field);
            return field;
        }

        /// <summary>
        /// A slider with its value written next to it. Set <c>value</c> to move it: the fill and the figure
        /// follow the change events.
        /// </summary>
        public static VisualElement Slider(float min, float max, float value, Func<float, string> format,
            Action<float> changed)
        {
            VisualElement line = Kit.Box("kit-slider__line");
            var slider = new Slider(min, max) { value = value };
            slider.AddToClassList(KitClass.Slider);

            // Our own fill: the built-in one appears after the first layout, too late to be painted.
            VisualElement fill = Kit.Box("kit-slider__fill", KitClass.Bar);
            slider.Q(className: UnityEngine.UIElements.Slider.trackerUssClassName).Add(fill);
            Action<float> fillTo = at => fill.style.width = Length.Percent(Mathf.InverseLerp(min, max, at) * 100f);
            fillTo(value);
            Label shown = Kit.Text(format(value), "kit-slider__value", "kit-data");
            slider.RegisterValueChangedCallback(change =>
            {
                shown.text = format(change.newValue);
                fillTo(change.newValue);
                changed?.Invoke(change.newValue);
            });
            line.Add(slider);
            line.Add(shown);
            return line;
        }

        /// <summary>One choice among a few, side by side. Repaint after a change.</summary>
        public static VisualElement Segmented(IReadOnlyList<string> options, int selected, Action<int> chosen)
        {
            VisualElement group = Kit.Box(KitClass.Segmented);
            for (var i = 0; i < options.Count; i++)
            {
                int index = i;
                Button button = Button(options[i], KitButtonKind.Discreet, null);
                button.EnableInClassList(KitClass.Selected, i == selected);
                button.clicked += () =>
                {
                    foreach (VisualElement other in group.Children())
                    {
                        other.EnableInClassList(KitClass.Selected, other == button);
                    }

                    chosen?.Invoke(index);
                };
                group.Add(button);
            }

            return group;
        }

        /// <summary>
        /// Filters side by side, without a frame. The caller sets <see cref="KitClass.Selected"/> and the
        /// texts with <see cref="SetText"/>, then repaints.
        /// </summary>
        public static VisualElement Chips(IReadOnlyList<Action> chosen)
        {
            VisualElement group = Kit.Box(KitClass.Chips);
            foreach (Action action in chosen)
            {
                group.Add(Button(string.Empty, KitButtonKind.Discreet, action));
            }

            return group;
        }

        public static void SetText(Button button, string text) =>
            button.Q<Label>(className: "kit-button__text").text = text;

        // The wash darkens or lights on hover and press, the ring shows the keyboard focus.
        internal static void Decorate(VisualElement control)
        {
            VisualElement wash = Kit.Box(KitClass.Wash);
            VisualElement ring = Kit.Box(KitClass.Ring);
            wash.pickingMode = PickingMode.Ignore;
            ring.pickingMode = PickingMode.Ignore;
            control.Add(wash);
            control.Add(ring);
        }

        private static string ClassOf(KitButtonKind kind) => kind switch
        {
            KitButtonKind.Primary => KitClass.Primary,
            KitButtonKind.Secondary => KitClass.Secondary,
            KitButtonKind.Danger => KitClass.Danger,
            KitButtonKind.Discreet => KitClass.Discreet,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
        };
    }
}
