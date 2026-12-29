using System;
using Cybertrap.Core.Model;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Shows the host states on the desks of one floor. It is told the states, it computes none.</summary>
    public sealed class FloorStateView : MonoBehaviour
    {
        [SerializeField] private UITheme _theme;
        [SerializeField] private DeskView[] _desks = Array.Empty<DeskView>();

        private Bounds[] _footprints = Array.Empty<Bounds>();

        public int Count => _desks.Length;

        public DeskView Desk(int index) => _desks[index];

        public void Initialize(UITheme theme, DeskView[] desks)
        {
            _theme = theme;
            _desks = desks;
            Refresh();
        }

        public void SetState(int desk, HostState state) => _desks[desk].Show(state, _theme.Floors.HostState.ShowHealthyBadge);

        public void SetShare(int desk, uint shares, bool mixed) => _desks[desk].ShowShares(shares, mixed);

        /// <summary>The renderer user values are not saved with the scene: they are set again on load.</summary>
        public void Refresh()
        {
            _footprints = new Bounds[_desks.Length];
            for (var i = 0; i < _desks.Length; i++)
            {
                _footprints[i] = _desks[i].Footprint;
                SetState(i, _desks[i].State);
            }
        }

        public int Pick(Ray ray) => DeskPicker.Pick(ray, _footprints);

        private void OnEnable() => Refresh();
    }
}
