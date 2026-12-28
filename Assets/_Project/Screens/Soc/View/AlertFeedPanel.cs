using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Events;
using Cybertrap.Screens.Soc.Feed;
using Cybertrap.Screens.Soc.Labels;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Soc.View
{
    /// <summary>The left column of mock-up 19: the filters and the list of alerts, newest first.</summary>
    internal sealed class AlertFeedPanel
    {
        private const string TitleName = "title";
        private const string WhereName = "where";
        private const string TimeName = "time";
        private const string BadgeName = "badge";
        private const string VerdictName = "verdict";

        private readonly SocContext _context;
        private readonly AlertFeedView _view;
        private readonly PaletteSet _palette;
        private readonly Action _selectionChanged;
        private readonly Dictionary<AlertFilter, Button> _filters = new Dictionary<AlertFilter, Button>();
        private readonly ListView _list;
        private readonly Label _empty;

        public AlertFeedPanel(SocContext context, AlertFeedView view, PaletteSet palette, Action selectionChanged)
        {
            _context = context;
            _view = view;
            _palette = palette;
            _selectionChanged = selectionChanged;
            Root = SocElements.Panel(context.Texts.Get(SocTextKeys.FeedTitle), "soc-feed", palette);
            Root.Add(NewFilterBar());
            _empty = SocElements.Text(context.Texts.Get(SocTextKeys.FeedEmpty), "soc-note");
            _empty.style.color = palette.Text;
            Root.Add(_empty);
            _list = NewList();
            Root.Add(_list);
        }

        public VisualElement Root { get; }

        public void Refresh()
        {
            List<AlertEntry> visible = _view.Visible();
            _list.itemsSource = visible;
            _list.RefreshItems();
            _empty.style.display = visible.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            RefreshFilter(AlertFilter.All, SocTextKeys.FilterAll);
            RefreshFilter(AlertFilter.Unqualified, SocTextKeys.FilterUnqualified);
            RefreshFilter(AlertFilter.Critical, SocTextKeys.FilterCritical);
        }

        private VisualElement NewFilterBar()
        {
            VisualElement bar = SocElements.Box("soc-filters");
            foreach (AlertFilter filter in (AlertFilter[])Enum.GetValues(typeof(AlertFilter)))
            {
                var button = new Button(() => Choose(filter));
                button.AddToClassList("soc-filter");
                _filters.Add(filter, button);
                bar.Add(button);
            }

            return bar;
        }

        private void Choose(AlertFilter filter)
        {
            _view.Filter = filter;
            Refresh();
        }

        private void RefreshFilter(AlertFilter filter, string textKey)
        {
            Button button = _filters[filter];
            button.text = _context.Texts.Format(textKey, _view.Count(filter));
            button.style.color = _palette.Text;
            button.style.backgroundColor = _view.Filter == filter ? _palette.Surface : Color.clear;
        }

        private ListView NewList()
        {
            // The list selects by position, and new alerts push every position down: the panel keeps the
            // selected alert itself, by number, and rows are clicked directly.
            var list = new ListView
            {
                makeItem = NewRow,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                selectionType = SelectionType.None,
            };
            list.bindItem = Bind;
            list.AddToClassList("soc-list");
            return list;
        }

        private void Select(VisualElement row)
        {
            _view.Select((int)row.userData);
            _list.RefreshItems();
            _selectionChanged();
        }

        private VisualElement NewRow()
        {
            VisualElement row = SocElements.Box("alert-row");
            row.Add(Named(BadgeName, "alert-badge"));
            VisualElement texts = SocElements.Box("alert-row__texts");
            texts.Add(Named(TitleName, "alert-row__title"));
            texts.Add(Named(WhereName, "alert-row__where"));
            row.Add(texts);
            row.Add(Named(VerdictName, "alert-row__verdict"));
            row.Add(Named(TimeName, "alert-row__time"));
            row.RegisterCallback<ClickEvent>(_ => Select(row));
            return row;
        }

        private static Label Named(string name, string className)
        {
            Label label = SocElements.Text(string.Empty, className);
            label.name = name;
            return label;
        }

        // Rows are reused by the list, so everything that depends on the alert is set again here.
        private void Bind(VisualElement row, int index)
        {
            var entry = (AlertEntry)_list.itemsSource[index];
            AlertDefinition alert = _context.Catalog.Get(entry.AlertId);
            bool selected = entry.Number == _view.SelectedNumber;
            row.userData = entry.Number;
            row.style.backgroundColor = selected ? _palette.Surface : Color.clear;
            row.style.borderLeftColor = selected ? _palette.AccentText : Color.clear;
            row.style.borderBottomColor = _palette.Rule;
            BindBadge(row.Q<Label>(BadgeName), alert.Severity);
            BindVerdict(row.Q<Label>(VerdictName), _context.Alerts.VerdictOf(entry.Number));
            SetText(row, TitleName, alert.Text);
            SetText(row, WhereName, Where(entry, alert));
            SetText(row, TimeName, CrisisTime.Format(entry.Step, _context.StepsPerGameSecond));
        }

        private void BindBadge(Label badge, AlertSeverity severity)
        {
            foreach (AlertSeverity other in (AlertSeverity[])Enum.GetValues(typeof(AlertSeverity)))
            {
                badge.EnableInClassList(ClassOf(other), other == severity);
            }

            badge.text = _context.Texts.Get(SocTextKeys.Severity(severity));
        }

        private void BindVerdict(Label tag, AlertVerdict verdict)
        {
            bool qualified = verdict != AlertVerdict.Unqualified;
            tag.style.display = qualified ? DisplayStyle.Flex : DisplayStyle.None;
            if (qualified)
            {
                tag.text = _context.Texts.Get(SocTextKeys.Verdict(verdict));
                tag.style.color = _palette.Text;
                SocElements.SetBorderColor(tag, _palette.Rule);
            }
        }

        private static string ClassOf(AlertSeverity severity)
        {
            return "alert-badge--" + severity.ToString().ToLowerInvariant();
        }

        private void SetText(VisualElement row, string name, string text)
        {
            Label label = row.Q<Label>(name);
            label.text = text;
            label.style.color = _palette.Text;
        }

        // Host and site for an alert about a host, else the tool that raised it.
        private string Where(AlertEntry entry, AlertDefinition alert)
        {
            if (entry.HostIndex == AlertRaised.NoHost)
            {
                return alert.Source;
            }

            var host = _context.Model.Hosts[entry.HostIndex];
            string site = _context.Texts.Get(_context.Model.Sites[host.SiteIndex].NameKey);
            return $"{host.Id} · {site}";
        }
    }
}
