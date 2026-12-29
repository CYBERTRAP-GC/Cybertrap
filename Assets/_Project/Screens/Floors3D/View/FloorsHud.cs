using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>The interface drawn over the floor: the site tabs, the view buttons and the help line.</summary>
    internal sealed class FloorsHud
    {
        public const string ScreenName = "floors-screen";
        private const float PercentPerUnit = 100f;

        private readonly VisualElement _root;
        private readonly VisualElement _screen;
        private readonly VisualElement _tabs;
        private readonly ZoneLabels _zones = new ZoneLabels();
        private KitColors _colors;

        public FloorsHud(VisualElement root, TextTable texts, KitColors colors, Action<int> turned, Action wholeFloor)
        {
            _root = root;
            _colors = colors;
            root.AddToClassList(KitClass.Root);
            // The panel covers the whole window: only the controls may take the pointer.
            root.style.flexGrow = 1;
            root.pickingMode = PickingMode.Ignore;
            // A click leaves no focus ring on a button.
            KitFocus.Track(root);

            _screen = Kit.Box("floors-screen");
            _screen.name = ScreenName;
            _screen.pickingMode = PickingMode.Ignore;
            _tabs = Kit.Box("floors-tabs");
            _tabs.pickingMode = PickingMode.Ignore;
            // Under the controls: a label never hides a button.
            _screen.Add(_zones.Root);
            _screen.Add(_tabs);
            _screen.Add(NewControls(texts, turned, wholeFloor));
            _screen.Add(NewHelp(texts));
            root.Add(_screen);
        }

        /// <summary>Draws the site tabs again, with the marker of the worst state of each.</summary>
        public void ShowTabs(IReadOnlyList<string> names, IReadOnlyList<HostState> worst, int selected,
            Action<int> chosen)
        {
            _tabs.Clear();
            _tabs.Add(KitTabs.Sites(names, worst, selected, index =>
            {
                chosen(index);
                Paint();
            }));
            Paint();
        }

        public void ShowZones(FloorSite site, IReadOnlyList<string> texts, HostStateStyle pictograms)
        {
            _zones.Show(site, texts, pictograms);
            Paint();
        }

        /// <summary>The camera moves: the zone labels follow it.</summary>
        public void Follow(Camera view, Vector3 origin) => _zones.Place(view, origin);

        public void Show(float coveredTop)
        {
            _screen.style.top = Length.Percent(coveredTop * PercentPerUnit);
            _screen.style.display = DisplayStyle.Flex;
        }

        public void Hide() => _screen.style.display = DisplayStyle.None;

        /// <summary>True where a control of this interface takes the pointer (screen pixels, origin bottom left).</summary>
        public bool Covers(Vector2 screenPosition)
        {
            if (_root.panel == null)
            {
                return false;
            }

            var flipped = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            return _root.panel.Pick(RuntimePanelUtils.ScreenToPanel(_root.panel, flipped)) != null;
        }

        private void Paint() => KitPaint.Apply(_root, _colors);

        private static VisualElement NewControls(TextTable texts, Action<int> turned, Action wholeFloor)
        {
            var controls = Kit.Box("floors-controls");
            controls.pickingMode = PickingMode.Ignore;
            controls.Add(KitControls.Button(texts.Get(FloorsConstants.TurnLeftKey), KitButtonKind.Secondary,
                () => turned(-1)));
            controls.Add(KitControls.Button(texts.Get(FloorsConstants.TurnRightKey), KitButtonKind.Secondary,
                () => turned(1)));
            controls.Add(KitControls.Button(texts.Get(FloorsConstants.WholeFloorKey), KitButtonKind.Secondary,
                wholeFloor));
            return controls;
        }

        private static VisualElement NewHelp(TextTable texts)
        {
            var help = Kit.Box("floors-help", KitClass.Card);
            help.pickingMode = PickingMode.Ignore;
            help.Add(Kit.Text(texts.Get(FloorsConstants.HelpKey), "floors-help__text", KitClass.Muted));
            return help;
        }
    }
}
