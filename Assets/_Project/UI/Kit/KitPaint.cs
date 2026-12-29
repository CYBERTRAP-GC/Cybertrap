using Cybertrap.Core.Model;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>
    /// Puts the colors that follow day or crisis on the kit classes under an element, as the screens of the
    /// team do from the palette. Sizes, fonts and fixed tints stay in Kit.uss. Call it again when the
    /// palette changes, or after changing what is selected.
    /// </summary>
    public static class KitPaint
    {
        private const float LightWashOnFill = 0.4f;
        private const float LightWashOnSurface = 0.2f;

        public static void Apply(VisualElement root, KitColors colors)
        {
            Walk(root, colors, colors.Palette.Text);
        }

        private static void Walk(VisualElement element, KitColors colors, Color? foreground)
        {
            foreground = Paint(element, colors, foreground);
            if (element.ClassListContains(KitClass.Icon) && foreground.HasValue)
            {
                element.style.unityBackgroundImageTintColor = foreground.Value;
            }

            for (var i = 0; i < element.hierarchy.childCount; i++)
            {
                Walk(element.hierarchy[i], colors, foreground);
            }
        }

        // Returns the foreground that the children take; null when the style sheet fixes it.
        private static Color? Paint(VisualElement element, KitColors colors, Color? inherited)
        {
            KitPalette palette = colors.Palette;
            if (element.ClassListContains(KitClass.Fill))
            {
                element.style.backgroundColor = palette.Night;
            }

            if (element.ClassListContains(KitClass.Root))
            {
                element.style.color = palette.Text;
                return palette.Text;
            }

            if (element.ClassListContains(KitClass.Panel) || element.ClassListContains(KitClass.Window))
            {
                Surface(element, palette.Slate, palette.Rule);
            }
            else if (element.ClassListContains(KitClass.Card) || element.ClassListContains(KitClass.Value))
            {
                Surface(element, palette.Surface, palette.Rule);
            }
            else if (element.ClassListContains(KitClass.Divided))
            {
                element.style.borderBottomColor = palette.Rule;
            }

            if (element.ClassListContains(KitClass.Row))
            {
                PaintRow(element, palette);
            }

            if (element.ClassListContains(KitClass.Veil))
            {
                element.style.backgroundColor = palette.Night;
            }

            return PaintControl(element, colors, inherited);
        }

        private static Color? PaintControl(VisualElement element, KitColors colors, Color? inherited)
        {
            KitPalette palette = colors.Palette;
            if (element.ClassListContains(KitClass.Button))
            {
                return PaintButton(element, colors);
            }

            if (element.ClassListContains(KitClass.Ring))
            {
                Border(element, palette.AccentText);
            }
            else if (element.ClassListContains(KitClass.Switch))
            {
                bool on = element.ClassListContains(KitClass.Selected);
                element.Q(className: KitClass.SwitchTrack).style.backgroundColor = on ? palette.AccentFill : palette.Rule;
                element.Q(className: KitClass.SwitchKnob).style.backgroundColor = palette.Light();
                PaintWash(element, palette.Text, palette.Surface, LightWashOnSurface);
            }
            else if (element.ClassListContains(KitClass.Field))
            {
                PaintField(element, palette);
            }
            else if (element.ClassListContains(KitClass.Slider))
            {
                PaintSlider(element, palette);
            }

            return PaintMarker(element, colors, inherited);
        }

        private static Color? PaintMarker(VisualElement element, KitColors colors, Color? inherited)
        {
            KitPalette palette = colors.Palette;
            foreach (HostState state in KitClass.States)
            {
                if (element.ClassListContains(KitClass.Picto(state)))
                {
                    element.style.backgroundColor = colors.State(state);
                    return palette.On(colors.State(state));
                }

                if (element.ClassListContains(KitClass.Segment(state)))
                {
                    element.style.backgroundColor = colors.State(state);
                }
            }

            if (element.ClassListContains(KitClass.Notch))
            {
                PaintNotch(element, colors);
            }
            else if (element.ClassListContains(KitClass.Track))
            {
                element.style.backgroundColor = palette.Rule;
            }
            else if (element.ClassListContains(KitClass.Bar))
            {
                element.style.backgroundColor = palette.AccentFill;
            }
            else if (element.ClassListContains(KitClass.Accent))
            {
                element.style.color = palette.AccentText;
                return palette.AccentText;
            }

            // Fixed tints (severities): the style sheet colors the text and the icon.
            return element.ClassListContains(KitClass.FixedTint) ? null : inherited;
        }

        private static Color? PaintButton(VisualElement button, KitColors colors)
        {
            KitPalette palette = colors.Palette;
            Color fill = Color.clear;
            Color border = palette.Rule;
            Color text = palette.Text;
            if (button.ClassListContains(KitClass.Danger))
            {
                fill = border = colors.DangerFill;
                text = palette.On(fill);
            }
            else if (button.ClassListContains(KitClass.Selected) && button.parent != null
                && button.parent.ClassListContains(KitClass.Chips))
            {
                fill = palette.Surface;
            }
            else if (button.ClassListContains(KitClass.Primary) || button.ClassListContains(KitClass.Selected))
            {
                fill = border = palette.AccentFill;
                text = palette.On(fill);
            }
            else if (button.ClassListContains(KitClass.Secondary))
            {
                fill = palette.Surface;
            }

            Surface(button, fill, border);
            button.style.color = text;

            // On a filled button the wash moves the fill away from its text, so hover never costs contrast.
            if (fill.a > 0f && fill != palette.Surface)
            {
                PaintWash(button, text == palette.Text ? palette.Night : palette.Text, fill, LightWashOnFill);
            }
            else
            {
                PaintWash(button, palette.Text, palette.Surface, LightWashOnSurface);
            }

            return text;
        }

        // Linear blending: a lighter layer shows far more than a darker one at the same opacity.
        private static void PaintWash(VisualElement control, Color wash, Color under, float lightAlpha)
        {
            VisualElement layer = control.Q(className: KitClass.Wash);
            wash.a = wash.grayscale < under.grayscale ? 1f : lightAlpha;
            layer.style.backgroundColor = wash;
        }

        // A selected row is told by its fill and by the bar on its left.
        private static void PaintRow(VisualElement row, KitPalette palette)
        {
            bool selected = row.ClassListContains(KitClass.Selected);
            row.style.backgroundColor = selected ? palette.Surface : Color.clear;
            row.style.borderLeftColor = selected ? palette.AccentText : Color.clear;
            row.style.borderBottomColor = palette.Rule;
            VisualElement wash = row.Q(className: KitClass.Wash);
            if (wash != null)
            {
                PaintWash(row, palette.Text, palette.Surface, LightWashOnSurface);
            }
        }

        private static void PaintField(VisualElement field, KitPalette palette)
        {
            VisualElement input = field.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                Surface(input, palette.Surface, palette.Rule);
                input.style.color = palette.Text;
            }
        }

        private static void PaintSlider(VisualElement slider, KitPalette palette)
        {
            VisualElement tracker = slider.Q(className: Slider.trackerUssClassName);
            VisualElement knob = slider.Q(className: Slider.draggerUssClassName);
            if (tracker != null)
            {
                Surface(tracker, palette.Rule, palette.Rule);
            }

            if (knob != null)
            {
                Surface(knob, palette.Light(), palette.AccentFill);
            }
        }

        // Filled notches say the level by their number; the color only adds the alarm.
        private static void PaintNotch(VisualElement notch, KitColors colors)
        {
            Color fill = colors.Palette.Rule;
            if (notch.ClassListContains(KitClass.NotchHigh))
            {
                fill = colors.DangerFill;
            }
            else if (notch.ClassListContains(KitClass.Selected))
            {
                fill = colors.States.Suspect;
            }

            notch.style.backgroundColor = fill;
        }

        private static void Surface(VisualElement element, Color fill, Color border)
        {
            element.style.backgroundColor = fill;
            Border(element, border);
        }

        private static void Border(VisualElement element, Color color)
        {
            element.style.borderTopColor = color;
            element.style.borderRightColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
        }
    }
}
