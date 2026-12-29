using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// Keeps the desks of one site in step with the hosts they stand for (US17). It reads the states again
    /// each time: a loaded save changes them without any event.
    /// </summary>
    public sealed class SiteStates
    {
        private readonly FloorStateView _view;
        private readonly TextTable _texts;
        private readonly int _minUnits;
        private readonly int[][] _hosts;
        private readonly HostTally[] _shown;
        private readonly string[] _names;
        private readonly HostTally _read = new HostTally();
        private bool _isDrawn;

        public SiteStates(FloorSite site, ItModel model, TextTable texts, float minShare)
        {
            _view = site.View;
            _texts = texts;
            _minUnits = UnityEngine.Mathf.CeilToInt(minShare * ShareCode.Units);
            _hosts = new int[_view.Count][];
            _names = new string[_view.Count];
            _shown = new HostTally[_view.Count];
            foreach (var zone in site.Zones)
            {
                var zoneName = texts.Get(FloorsConstants.ZoneKeyPrefix + zone.DeskId);
                var slices = HostSlices.Split(model, zone.DeskId, zone.StationCount);
                for (var i = 0; i < zone.StationCount; i++)
                {
                    var station = zone.FirstStation + i;
                    _hosts[station] = slices[i];
                    _shown[station] = new HostTally();
                    _names[station] = NameOf(model, zoneName, station, i + 1);
                }
            }
        }

        /// <summary>The most severe state on the site, for the marker of its tab.</summary>
        public HostState Worst { get; private set; }

        public IReadOnlyList<int> HostsOf(int station) => _hosts[station];

        public HostTally TallyOf(int station) => _shown[station];

        /// <returns>True when a desk changed.</returns>
        public bool Refresh(IHostStates states)
        {
            var changed = false;
            for (var station = 0; station < _hosts.Length; station++)
            {
                _read.Clear();
                foreach (var host in _hosts[station])
                {
                    _read.Add(states.StateOf(host));
                }

                if (_isDrawn && _read.Equals(_shown[station]))
                {
                    continue;
                }

                _shown[station].CopyFrom(_read);
                Draw(station);
                changed = true;
            }

            _isDrawn = true;
            if (changed)
            {
                Worst = WorstOfAll();
            }

            return changed;
        }

        private void Draw(int station)
        {
            var tally = _shown[station];
            _view.SetState(station, tally.Dominant);
            _view.SetShare(station, ShareCode.Encode(tally, _minUnits), tally.IsMixed);
            _view.Desk(station).SetName(Describe(station, tally));
        }

        // A rack is one server, named after it; a desk is numbered within its zone.
        private string NameOf(ItModel model, string zoneName, int station, int number)
        {
            if (_view.Desk(station).HasTile)
            {
                return _texts.Format(FloorsConstants.StationNameKey, zoneName, number);
            }

            var hosts = _hosts[station];
            return hosts.Length == 0
                ? zoneName
                : _texts.Format(FloorsConstants.RackNameKey, zoneName, model.Hosts[hosts[0]].Id);
        }

        // The state is always written out: it never rests on a color alone.
        private string Describe(int station, HostTally tally)
        {
            var parts = new List<string> { _names[station] };
            var isDesk = _view.Desk(station).HasTile;
            if (isDesk)
            {
                parts.Add(_texts.Format(FloorsConstants.StationHostsKey, tally.Total));
            }

            if (!isDesk || tally.Worst == HostState.Healthy)
            {
                parts.Add(_texts.Get(FloorsNames.StateKey(tally.Worst)));
            }
            else
            {
                foreach (var state in HostTally.MostSevereFirst)
                {
                    if (state != HostState.Healthy && tally.Of(state) > 0)
                    {
                        parts.Add(_texts.Format(FloorsConstants.StateCountKey,
                            _texts.Get(FloorsNames.StateKey(state)), tally.Of(state)));
                    }
                }
            }

            return string.Join(FloorsConstants.NameSeparator, parts);
        }

        private HostState WorstOfAll()
        {
            var all = new HostTally();
            foreach (var tally in _shown)
            {
                all.Add(tally.Worst);
            }

            return all.Worst;
        }
    }
}
