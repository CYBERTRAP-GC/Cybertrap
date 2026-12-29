using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// One site of the floors screen: its room, the walls on its four sides and the zones of its desks.
    /// Walls facing the camera are swapped for curbs, so turning the view never hides a desk.
    /// </summary>
    public sealed class FloorSite : MonoBehaviour
    {
        [Serializable]
        public struct Side
        {
            public Vector3 Outward;
            public GameObject Walls;
            public GameObject Curbs;
        }

        [Serializable]
        public struct Corner
        {
            public int FirstSide;
            public int SecondSide;
            public GameObject Wall;
            public GameObject Curb;
        }

        /// <summary>A desk of the IT model: a group of hosts shown by one or more desks of the floor.</summary>
        [Serializable]
        public struct Zone
        {
            public string DeskId;

            /// <summary>Floor of a desk zone, x east and y north; empty for a server room.</summary>
            public Rect Floor;

            /// <summary>Where the name of a server room stands, above its racks.</summary>
            public Vector3 LabelAnchor;
            public int FirstStation;
            public int StationCount;
        }

        [SerializeField] private string _siteId;
        [SerializeField] private Vector3 _roomSize;
        [SerializeField] private FloorStateView _view;
        [SerializeField] private Side[] _sides = Array.Empty<Side>();
        [SerializeField] private Corner[] _corners = Array.Empty<Corner>();
        [SerializeField] private Zone[] _zones = Array.Empty<Zone>();

        public string SiteId => _siteId;

        public Vector3 RoomSize => _roomSize;

        public Vector3 Center => transform.position + Vector3.up * (_roomSize.y / 2f);

        public FloorStateView View => _view;

        public IReadOnlyList<Zone> Zones => _zones;

        public void Initialize(string siteId, Vector3 roomSize, FloorStateView view, Side[] sides, Corner[] corners,
            Zone[] zones)
        {
            _siteId = siteId;
            _roomSize = roomSize;
            _view = view;
            _sides = sides;
            _corners = corners;
            _zones = zones;
        }

        /// <summary>Raises the walls behind the floor for this camera angle and lowers the others.</summary>
        public void Face(float yawDegrees)
        {
            foreach (var side in _sides)
            {
                var far = IsometricFraming.IsFarSide(side.Outward, yawDegrees);
                side.Walls.SetActive(far);
                side.Curbs.SetActive(!far);
            }

            foreach (var corner in _corners)
            {
                var far = IsometricFraming.IsFarSide(_sides[corner.FirstSide].Outward, yawDegrees)
                    && IsometricFraming.IsFarSide(_sides[corner.SecondSide].Outward, yawDegrees);
                corner.Wall.SetActive(far);
                corner.Curb.SetActive(!far);
            }
        }
    }
}
