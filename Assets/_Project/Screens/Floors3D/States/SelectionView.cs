using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>One selected desk at a time: dashed square on the floor, host name above.</summary>
    public sealed class SelectionView : MonoBehaviour
    {
        [SerializeField] private UITheme _theme;
        [SerializeField] private FloorStateView _floor;
        [SerializeField] private Camera _camera;
        [SerializeField] private MeshRenderer _marker;
        [SerializeField] private RectTransform _label;
        [SerializeField] private Text _hostName;
        [SerializeField] private int _selected = DeskPicker.None;

        public int Selected => _selected;

        public void Select(int desk)
        {
            _selected = desk;
            var shown = desk != DeskPicker.None;
            _marker.gameObject.SetActive(shown);
            _label.gameObject.SetActive(shown);
            if (!shown)
            {
                return;
            }

            var view = _floor.Desk(desk);
            var style = _theme.Floors.Selection;
            var center = view.Footprint.center;
            _marker.transform.position = new Vector3(center.x, style.FloorOffset, center.z);
            _hostName.text = view.HostName;
            _label.sizeDelta = new Vector2(_hostName.preferredWidth, style.FontSize) + 2f * style.Padding;
            Place();
        }

        /// <summary>The label keeps its size on screen, so it is sharp at every zoom; only its place follows.</summary>
        public void Place()
        {
            if (_selected == DeskPicker.None)
            {
                return;
            }

            var desk = _floor.Desk(_selected);
            var style = _theme.Floors.Selection;
            var above = desk.Anchor + Vector3.up * (desk.BadgeShown ? style.LabelHeight : style.BareLabelHeight);
            Vector2 point = _camera.WorldToViewportPoint(above);
            _label.anchorMin = point;
            _label.anchorMax = point;
        }

        private void LateUpdate() => Place();
    }
}
