using System.Collections.Generic;
using Cybertrap.Core.Model;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>Mood in notches, split of the workstations by state, progress of an action.</summary>
    public static class KitGauges
    {
        private const int HighMoodFrom = 4;

        public static VisualElement Mood(int level, string word)
        {
            VisualElement gauge = Kit.Box("kit-mood");
            VisualElement notches = Kit.Box("kit-mood__notches");
            int shown = KitGaugeMath.MoodLevel(level);
            for (var i = 0; i < KitGaugeMath.MoodNotches; i++)
            {
                VisualElement notch = Kit.Box(KitClass.Notch);
                notch.EnableInClassList(KitClass.Selected, i < shown);
                notch.EnableInClassList(KitClass.NotchHigh, i < shown && shown >= HighMoodFrom);
                notches.Add(notch);
            }

            gauge.Add(notches);
            gauge.Add(Kit.Text(word, "kit-mood__word", KitClass.Muted));
            return gauge;
        }

        /// <summary>Counts and names in the order of <see cref="HostState"/>; the legend repeats every part.</summary>
        public static VisualElement Split(IReadOnlyList<int> counts, IReadOnlyList<string> names)
        {
            VisualElement split = Kit.Box("kit-split");
            VisualElement bar = Kit.Box("kit-split__bar");
            VisualElement legend = Kit.Box("kit-split__legend");
            float[] shares = KitGaugeMath.Shares(counts);
            for (var i = 0; i < counts.Count; i++)
            {
                HostState state = KitClass.States[i];
                if (shares[i] > 0f)
                {
                    VisualElement part = Kit.Box("kit-split__part", KitClass.Segment(state));
                    part.style.flexGrow = shares[i];
                    bar.Add(part);
                }

                VisualElement entry = Kit.Box("kit-split__entry");
                entry.Add(KitMarkers.Picto(state));
                entry.Add(Kit.Text(names[i], "kit-split__name"));
                entry.Add(Kit.Text(counts[i].ToString(), "kit-split__count", "kit-mono-semibold"));
                legend.Add(entry);
            }

            split.Add(bar);
            split.Add(legend);
            return split;
        }

        public static VisualElement Progress(string name, string remaining, float done01)
        {
            VisualElement progress = Kit.Box("kit-progress");
            VisualElement head = Kit.Box("kit-progress__head");
            head.Add(Kit.Text(name, "kit-progress__name"));
            head.Add(Kit.Text(remaining, "kit-progress__time", "kit-data"));
            VisualElement track = Kit.Box("kit-progress__track", KitClass.Track);
            VisualElement bar = Kit.Box("kit-progress__bar", KitClass.Bar);
            bar.style.width = Length.Percent(KitGaugeMath.Progress(done01) * 100f);
            track.Add(bar);
            progress.Add(head);
            progress.Add(track);
            return progress;
        }
    }
}
