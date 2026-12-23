using System;
using Cybertrap.Core.Screens;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// The interface drawn over every screen, in its own panel above theirs: the banner, the screen bar
    /// and the messages. It loads nothing: whoever opens it gives what it reads and the palette state.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class ShellView : MonoBehaviour
    {
        [Tooltip("The layout and fixed tints of the shared interface, from the theme folder.")]
        [SerializeField] private StyleSheet _styleSheet;

        private VisualElement _root;
        private VisualElement _chrome;
        private TopBanner _banner;
        private ScreenBar _bar;
        private ShellMessages _messages;

        /// <summary>A tab of the screen bar was chosen.</summary>
        public event Action<ScreenDefinition> ScreenRequested;

        public event Action CoveredTopChanged;

        /// <summary>Share of the window height, from the top, hidden by the banner and the bar (0 to 1).</summary>
        public float CoveredTop { get; private set; }

        public void Show(ShellContext context, PaletteSet palette)
        {
            _root = GetComponent<UIDocument>().rootVisualElement;
            _root.styleSheets.Add(_styleSheet);
            _root.style.flexGrow = 1;
            // The panel covers the whole window: only what is drawn on it may take the pointer.
            _root.pickingMode = PickingMode.Ignore;

            _chrome = new VisualElement { pickingMode = PickingMode.Ignore };
            _banner = new TopBanner(context, palette);
            _chrome.Add(_banner.Root);
            if (context.Screens.AllowsSwitching)
            {
                _bar = new ScreenBar(context, palette, screen => ScreenRequested?.Invoke(screen));
                _chrome.Add(_bar.Root);
            }

            _messages = new ShellMessages(palette, context.NoticeSeconds);
            _root.Add(_chrome);
            _root.Add(_messages.Root);
            _chrome.RegisterCallback<GeometryChangedEvent>(_ => Measure());
            Redraw();
        }

        public void ShowNotice(string text)
        {
            _messages.ShowNotice(text, Time.unscaledTime);
        }

        /// <param name="text">A message that stays where the screen should be, or null for none.</param>
        public void ShowNote(string text)
        {
            _messages.ShowNote(text);
        }

        private void LateUpdate()
        {
            if (_root != null)
            {
                Redraw();
            }
        }

        private void Redraw()
        {
            _banner.Refresh();
            _bar?.Refresh();
            _messages.Tick(Time.unscaledTime);
        }

        private void Measure()
        {
            float window = _root.panel.visualTree.layout.height;
            float covered = window > 0 ? _chrome.layout.height / window : 0;
            if (!Mathf.Approximately(covered, CoveredTop))
            {
                CoveredTop = covered;
                CoveredTopChanged?.Invoke();
            }
        }
    }
}
