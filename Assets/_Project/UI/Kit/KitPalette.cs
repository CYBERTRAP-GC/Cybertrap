using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.UI.Kit
{
    /// <summary>The seven slots of a <see cref="PaletteSet"/> as values, so that two palettes can be blended.</summary>
    public readonly struct KitPalette
    {
        public KitPalette(Color night, Color slate, Color surface, Color rule, Color text, Color accentText,
            Color accentFill)
        {
            Night = night;
            Slate = slate;
            Surface = surface;
            Rule = rule;
            Text = text;
            AccentText = accentText;
            AccentFill = accentFill;
        }

        public Color Night { get; }

        public Color Slate { get; }

        public Color Surface { get; }

        public Color Rule { get; }

        public Color Text { get; }

        public Color AccentText { get; }

        public Color AccentFill { get; }

        public static KitPalette From(PaletteSet set) =>
            new KitPalette(set.Night, set.Slate, set.Surface, set.Rule, set.Text, set.AccentText, set.AccentFill);

        /// <summary>Day to crisis: <paramref name="crisis01"/> goes from 0 to 1.</summary>
        public static KitPalette Blend(KitPalette from, KitPalette to, float crisis01) => new KitPalette(
            Color.Lerp(from.Night, to.Night, crisis01), Color.Lerp(from.Slate, to.Slate, crisis01),
            Color.Lerp(from.Surface, to.Surface, crisis01), Color.Lerp(from.Rule, to.Rule, crisis01),
            Color.Lerp(from.Text, to.Text, crisis01), Color.Lerp(from.AccentText, to.AccentText, crisis01),
            Color.Lerp(from.AccentFill, to.AccentFill, crisis01));

        /// <summary>The color to write on a fill: the night or the text of the palette, whichever reads better.</summary>
        public Color On(Color fill) =>
            ContrastRatio.Between(Night, fill) >= ContrastRatio.Between(Text, fill) ? Night : Text;

        /// <summary>The lighter of the text and surface slots: knobs of switches and sliders.</summary>
        public Color Light() => Text.grayscale >= Surface.grayscale ? Text : Surface;
    }
}
