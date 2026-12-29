using System;
using Cybertrap.Core.Model;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// The renderers of one desk or server rack. A desk stands for a group of hosts (ADR 0004): there is one
    /// of these per desk, never one object per simulated host. A rack has no floor tile.
    /// </summary>
    [Serializable]
    public sealed class DeskView
    {
        [SerializeField] private string _hostName;
        [SerializeField] private HostState _state;
        [SerializeField] private Vector3 _anchor;
        [SerializeField] private Bounds _footprint;
        [SerializeField] private MeshRenderer _screen;
        [SerializeField] private MeshRenderer _tile;
        [SerializeField] private MeshRenderer _badge;
        [SerializeField] private GameObject _reaction;

        public DeskView(string hostName, HostState state, Vector3 anchor, Bounds footprint,
            MeshRenderer screen, MeshRenderer tile, MeshRenderer badge, GameObject reaction)
        {
            _hostName = hostName;
            _state = state;
            _anchor = anchor;
            _footprint = footprint;
            _screen = screen;
            _tile = tile;
            _badge = badge;
            _reaction = reaction;
        }

        public string HostName => _hostName;

        public bool HasTile => _tile != null;

        /// <summary>The name is player text: the screen sets it from the language tables.</summary>
        public void SetName(string hostName) => _hostName = hostName;

        public HostState State => _state;

        public bool BadgeShown => _badge.enabled;

        /// <summary>Floor point under the monitor: the pictogram and the label stand above it.</summary>
        public Vector3 Anchor => _anchor;

        /// <summary>Volume of the desk and its seat, for picking and for the selection square.</summary>
        public Bounds Footprint => _footprint;

        /// <summary>One index per renderer drives the screen, the floor tile and the pictogram together.</summary>
        public void Show(HostState state, bool showHealthyBadge)
        {
            _state = state;
            var index = (uint)state;
            _screen.SetShaderUserValue(index);
            _badge.SetShaderUserValue(index);
            if (_tile != null)
            {
                _tile.SetShaderUserValue(index);
                _tile.enabled = state != HostState.Healthy;
            }

            _badge.enabled = showHealthyBadge || state != HostState.Healthy;
            if (_reaction != null)
            {
                _reaction.SetActive(state == HostState.Infected || state == HostState.Encrypted);
            }
        }
    }
}
