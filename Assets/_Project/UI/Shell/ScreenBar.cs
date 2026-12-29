using System;
using System.Collections.Generic;
using Cybertrap.Core.Screens;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;
using KitElements = Cybertrap.UI.Kit.Kit;

namespace Cybertrap.UI.Shell
{
    /// <summary>The tabs under the banner (US43): one per screen, with its number key and a lock while it is closed.</summary>
    public sealed class ScreenBar
    {
        public const string TabNamePrefix = "screen-tab-";
        public const string ActiveClass = "screen-tab--active";
        public const string LockedClass = "screen-tab--locked";

        private readonly ScreenNavigator _navigator;
        private readonly PaletteSet _palette;
        private readonly List<Tab> _tabs = new List<Tab>();

        public ScreenBar(ShellContext context, PaletteSet palette, Action<ScreenDefinition> requested)
        {
            _navigator = context.Screens;
            _palette = palette;
            Root = new VisualElement();
            Root.AddToClassList("screen-bar");
            Root.style.backgroundColor = palette.Night;
            Root.style.borderBottomColor = palette.Rule;
            Root.style.color = palette.Text;
            foreach (ScreenDefinition screen in _navigator.Screens)
            {
                Tab tab = NewTab(screen, context.Texts.Get(screen.TextKey), requested);
                _tabs.Add(tab);
                Root.Add(tab.Button);
            }
        }

        public VisualElement Root { get; }

        /// <summary>Shows which screen is open and which ones are locked. Writes only what changed.</summary>
        public void Refresh()
        {
            foreach (Tab tab in _tabs)
            {
                bool isActive = _navigator.Current == tab.Screen;
                bool isLocked = _navigator.IsLocked(tab.Screen);
                if (tab.IsDrawn && tab.IsActive == isActive && tab.IsLocked == isLocked)
                {
                    continue;
                }

                tab.IsDrawn = true;
                tab.IsActive = isActive;
                tab.IsLocked = isLocked;
                Paint(tab);
            }
        }

        private void Paint(Tab tab)
        {
            tab.Button.EnableInClassList(ActiveClass, tab.IsActive);
            tab.Button.EnableInClassList(LockedClass, tab.IsLocked);
            tab.Button.style.borderBottomColor = tab.IsActive ? _palette.AccentText : Color.clear;
            tab.Badge.style.backgroundColor = tab.IsActive ? _palette.AccentFill : _palette.Surface;

            // A locked screen is greyed and has a padlock: never the color alone.
            tab.Lock.style.display = tab.IsLocked ? DisplayStyle.Flex : DisplayStyle.None;
            tab.Lock.style.unityBackgroundImageTintColor = _palette.Text;
        }

        private static Tab NewTab(ScreenDefinition screen, string title, Action<ScreenDefinition> requested)
        {
            var button = new Button(() => requested(screen)) { name = TabNamePrefix + screen.Id };
            button.AddToClassList("screen-tab");

            var badge = new Label(screen.Key.ToString());
            badge.AddToClassList("screen-tab__key");
            var name = new Label(title);
            name.AddToClassList("screen-tab__name");
            VisualElement padlock = KitElements.Icon(KitIconId.Lock, "screen-tab__lock");

            button.Add(badge);
            button.Add(name);
            button.Add(padlock);
            return new Tab(screen, button, badge, padlock);
        }

        private sealed class Tab
        {
            public Tab(ScreenDefinition screen, Button button, VisualElement badge, VisualElement padlock)
            {
                Screen = screen;
                Button = button;
                Badge = badge;
                Lock = padlock;
            }

            public ScreenDefinition Screen { get; }

            public Button Button { get; }

            public VisualElement Badge { get; }

            public VisualElement Lock { get; }

            public bool IsDrawn { get; set; }

            public bool IsActive { get; set; }

            public bool IsLocked { get; set; }
        }
    }
}
