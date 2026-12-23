using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;

namespace Cybertrap.Screens.Soc.Feed
{
    /// <summary>What the feed shows: the alerts that pass the filter, newest first, and the selected one.</summary>
    public sealed class AlertFeedView
    {
        public const int NoSelection = 0;

        private readonly IAlertFeed _feed;
        private readonly AlertCatalog _catalog;
        private readonly List<AlertEntry> _visible = new List<AlertEntry>();

        public AlertFeedView(IAlertFeed feed, AlertCatalog catalog)
        {
            _feed = feed ?? throw new ArgumentNullException(nameof(feed));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public AlertFilter Filter { get; set; }

        /// <summary>Number of the selected alert, or <see cref="NoSelection"/>. A filter does not clear it.</summary>
        public int SelectedNumber { get; private set; }

        public void Select(int number)
        {
            SelectedNumber = number;
        }

        public int Count(AlertFilter filter)
        {
            int count = 0;
            for (int i = 0; i < _feed.Count; i++)
            {
                if (Passes(_feed.At(i), filter))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Rebuilds and returns the shown alerts. The same list every time, so a list view can keep it.</summary>
        public List<AlertEntry> Visible()
        {
            _visible.Clear();
            for (int i = _feed.Count - 1; i >= 0; i--)
            {
                AlertEntry entry = _feed.At(i);
                if (Passes(entry, Filter))
                {
                    _visible.Add(entry);
                }
            }

            return _visible;
        }

        public bool TryGetSelected(out AlertEntry entry)
        {
            bool found = SelectedNumber > NoSelection && SelectedNumber <= _feed.Count;
            entry = found ? _feed.At(SelectedNumber - 1) : default;
            return found;
        }

        private bool Passes(AlertEntry entry, AlertFilter filter)
        {
            switch (filter)
            {
                case AlertFilter.Unqualified:
                    return _feed.VerdictOf(entry.Number) == AlertVerdict.Unqualified;
                case AlertFilter.Critical:
                    return _catalog.Get(entry.AlertId).Severity == AlertSeverity.Critical;
                default:
                    return true;
            }
        }
    }
}
