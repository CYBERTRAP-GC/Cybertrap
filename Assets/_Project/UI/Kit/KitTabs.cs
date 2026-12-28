using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>
    /// The site tabs of the Floors screen: one per site, with the marker of its worst state. A healthy site
    /// has no marker. Screen tabs and banner belong to the shell (T024, T025) and are only restyled.
    /// </summary>
    public static class KitTabs
    {
        public static VisualElement Sites(IReadOnlyList<string> names, IReadOnlyList<HostState> worst, int selected,
            Action<int> chosen)
        {
            VisualElement tabs = KitControls.Segmented(names, selected, chosen);
            tabs.AddToClassList("kit-sites");
            tabs.AddToClassList(KitClass.Card);
            var index = 0;
            foreach (VisualElement button in tabs.Children())
            {
                if (worst[index] != HostState.Healthy)
                {
                    button.Add(KitMarkers.Picto(worst[index]));
                }

                index++;
            }

            return tabs;
        }
    }
}
