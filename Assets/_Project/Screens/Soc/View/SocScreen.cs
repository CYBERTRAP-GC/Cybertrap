using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Screens.Soc.Feed;
using Cybertrap.Screens.Soc.Labels;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Soc.View
{
    /// <summary>
    /// The SOC screen (US25), built with UI Toolkit (ADR 0002, D3): the alert feed, the place of the
    /// logs (T067) and a short host sheet. The screen does not load anything: whoever opens it gives
    /// what it reads and the palette state. Hidden, it stops displaying its elements: disabling the
    /// document would throw them away.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class SocScreen : MonoBehaviour, IShellScreen
    {
        private const float PercentPerUnit = 100f;

        [Tooltip("The layout and fixed tints of the screen, from the theme folder.")]
        [SerializeField] private StyleSheet _styleSheet;

        private readonly List<IDisposable> _subscriptions = new List<IDisposable>();
        private AlertFeedPanel _feed;
        private HostSheetPanel _sheet;
        private VerdictBar _verdicts;
        private VisualElement _screen;
        private IAlertFeed _alerts;
        private int _shownRevision;
        private bool _isOutdated;

        // No field to type in yet.
        public bool CapturesKeyboard => false;

        public void Show(SocContext context, PaletteSet palette)
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.styleSheets.Add(_styleSheet);
            // The panel covers the whole window: only the screen itself may take the pointer.
            root.style.flexGrow = 1;
            root.pickingMode = PickingMode.Ignore;
            var view = new AlertFeedView(context.Alerts, context.Catalog);
            _sheet = new HostSheetPanel(context, view, palette);
            _verdicts = new VerdictBar(context, view);
            _sheet.Root.Add(_verdicts.Root);
            _feed = new AlertFeedPanel(context, view, palette, RefreshSelection);
            _alerts = context.Alerts;

            _screen = SocElements.Box("soc-screen");
            _screen.style.backgroundColor = palette.Night;
            _screen.Add(_feed.Root);
            _screen.Add(NewLogsPlaceholder(context, palette));
            _screen.Add(_sheet.Root);
            root.Add(_screen);

            _subscriptions.Add(context.Events.Subscribe<HostStateChanged>(_ => _isOutdated = true));
            _isOutdated = true;
        }

        public void OnShow(float coveredTop)
        {
            _screen.StretchToParentSize();
            _screen.style.top = Length.Percent(coveredTop * PercentPerUnit);
            _screen.style.display = DisplayStyle.Flex;
        }

        public void OnHide()
        {
            _screen.style.display = DisplayStyle.None;
        }

        // One redraw per frame, however many events the steps of the frame delivered.
        private void LateUpdate()
        {
            if (_alerts == null || (!_isOutdated && _alerts.Revision == _shownRevision))
            {
                return;
            }

            _isOutdated = false;
            _shownRevision = _alerts.Revision;
            _feed.Refresh();
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            _sheet.Refresh();
            _verdicts.Refresh();
        }

        private void OnDestroy()
        {
            foreach (IDisposable subscription in _subscriptions)
            {
                subscription.Dispose();
            }

            _subscriptions.Clear();
        }

        private static VisualElement NewLogsPlaceholder(SocContext context, PaletteSet palette)
        {
            VisualElement panel = SocElements.Panel(context.Texts.Get(SocTextKeys.LogsTitle), "soc-logs", palette);
            Label note = SocElements.Text(context.Texts.Get(SocTextKeys.LogsPending), "soc-note");
            note.style.color = palette.Text;
            panel.Add(note);
            return panel;
        }
    }
}
