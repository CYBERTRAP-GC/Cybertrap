using System.Collections.Generic;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// The name of each zone over the floor, with its number of hosts. A server room is labelled above its
    /// racks. A desk zone is labelled under the nearest corner of its floor, so the label stays clear of its
    /// own desks from every side, or further along an edge when that would cover another label, a pictogram
    /// or a server rack.
    /// </summary>
    internal sealed class ZoneLabels
    {
        public const string LabelClass = "floors-zone";
        private const string AboveClass = "floors-zone--above";

        private readonly VisualElement _root = Kit.Box("floors-zones");
        private readonly List<VisualElement> _labels = new List<VisualElement>();
        private readonly List<FloorSite.Zone> _zones = new List<FloorSite.Zone>();
        private readonly List<Rect> _stations = new List<Rect>();
        private readonly List<Rect> _obstacles = new List<Rect>();
        private readonly List<Rect> _placed = new List<Rect>();
        private readonly Vector2[] _corners = new Vector2[4];
        private readonly Vector2[] _anchors = new Vector2[3];
        private FloorStateView _floor;
        private HostStateStyle _pictograms;

        public ZoneLabels()
        {
            _root.pickingMode = PickingMode.Ignore;
        }

        public VisualElement Root => _root;

        /// <summary>Writes the labels of another site. Repaint and place them after this.</summary>
        public void Show(FloorSite site, IReadOnlyList<string> texts, HostStateStyle pictograms)
        {
            _pictograms = pictograms;
            _root.Clear();
            _labels.Clear();
            _zones.Clear();
            _floor = site.View;
            for (var i = 0; i < site.Zones.Count; i++)
            {
                var label = Kit.Box(LabelClass, KitClass.Card);
                label.EnableInClassList(AboveClass, IsRoom(site.Zones[i]));
                label.pickingMode = PickingMode.Ignore;
                label.Add(Kit.Text(texts[i], "floors-zone__text", "kit-semibold"));
                _root.Add(label);
                _labels.Add(label);
                _zones.Add(site.Zones[i]);
            }
        }

        public void Place(Camera view, Vector3 origin)
        {
            if (_root.panel == null || _floor == null)
            {
                return;
            }

            MeasureStations(view, origin);
            _placed.Clear();
            for (var i = 0; i < _zones.Count; i++)
            {
                if (IsRoom(_zones[i]))
                {
                    var anchor = ToPanel(view, origin + _zones[i].LabelAnchor);
                    var size = SizeOf(i);
                    _placed.Add(LabelPlacement.Under(anchor - new Vector2(0f, size.y), size));
                    MoveTo(i, anchor);
                }
            }

            for (var i = 0; i < _zones.Count; i++)
            {
                if (!IsRoom(_zones[i]))
                {
                    PlaceUnderFloor(i, view, origin);
                }
            }
        }

        private static bool IsRoom(FloorSite.Zone zone) => zone.Floor.width <= 0f;

        private void PlaceUnderFloor(int index, Camera view, Vector3 origin)
        {
            var zone = _zones[index];
            var area = zone.Floor;
            // In order around the floor, so that neighbours in the array share an edge.
            _corners[0] = ToPanel(view, origin + new Vector3(area.xMin, 0f, area.yMin));
            _corners[1] = ToPanel(view, origin + new Vector3(area.xMin, 0f, area.yMax));
            _corners[2] = ToPanel(view, origin + new Vector3(area.xMax, 0f, area.yMax));
            _corners[3] = ToPanel(view, origin + new Vector3(area.xMax, 0f, area.yMin));

            var nearest = 0;
            for (var i = 1; i < _corners.Length; i++)
            {
                // Panel y grows downwards.
                nearest = _corners[i].y > _corners[nearest].y ? i : nearest;
            }

            _anchors[0] = _corners[nearest];
            _anchors[1] = (_corners[nearest] + _corners[(nearest + 1) % 4]) / 2f;
            _anchors[2] = (_corners[nearest] + _corners[(nearest + 3) % 4]) / 2f;

            _obstacles.Clear();
            _obstacles.AddRange(_placed);
            for (var station = 0; station < _stations.Count; station++)
            {
                if (station < zone.FirstStation || station >= zone.FirstStation + zone.StationCount)
                {
                    _obstacles.Add(_stations[station]);
                }
            }

            var size = SizeOf(index);
            var chosen = LabelPlacement.Choose(_anchors, size, _obstacles);
            _placed.Add(LabelPlacement.Under(chosen, size));
            MoveTo(index, chosen);
        }

        // What a label must not cover: the pictogram and bar over each desk, shown or not so that labels
        // do not move when a state changes, and the racks as a whole. A healthy desk may be covered.
        private void MeasureStations(Camera view, Vector3 origin)
        {
            _stations.Clear();
            for (var station = 0; station < _floor.Count; station++)
            {
                var desk = _floor.Desk(station);
                var area = PictogramArea(view, desk.BadgePosition);
                if (!desk.HasTile)
                {
                    area = Include(area, view, origin, desk.Footprint);
                }

                _stations.Add(area);
            }
        }

        private Rect PictogramArea(Camera view, Vector3 position)
        {
            var center = ToPanel(view, position);
            var meter = Vector2.Distance(center, ToPanel(view, position + view.transform.up));
            var half = Mathf.Max(_pictograms.BarWidth, _pictograms.BadgeDiameter) / 2f;
            var top = _pictograms.BadgeDiameter / 2f;
            var bottom = _pictograms.BarDrop + _pictograms.BarHeight / 2f;
            return Rect.MinMaxRect(center.x - half * meter, center.y - top * meter,
                center.x + half * meter, center.y + bottom * meter);
        }

        private Rect Include(Rect area, Camera view, Vector3 origin, Bounds volume)
        {
            var min = area.min;
            var max = area.max;
            for (var corner = 0; corner < 8; corner++)
            {
                var point = ToPanel(view, origin + new Vector3(
                    (corner & 1) == 0 ? volume.min.x : volume.max.x,
                    (corner & 2) == 0 ? volume.min.y : volume.max.y,
                    (corner & 4) == 0 ? volume.min.z : volume.max.z));
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private Vector2 ToPanel(Camera view, Vector3 world) =>
            _root.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(_root.panel, world, view));

        // Not laid out yet on the first frame: the label then takes no room.
        private Vector2 SizeOf(int index)
        {
            var style = _labels[index].resolvedStyle;
            return float.IsNaN(style.width) ? Vector2.zero : new Vector2(style.width, style.height);
        }

        private void MoveTo(int index, Vector2 anchor)
        {
            _labels[index].style.left = anchor.x;
            _labels[index].style.top = anchor.y;
        }
    }
}
