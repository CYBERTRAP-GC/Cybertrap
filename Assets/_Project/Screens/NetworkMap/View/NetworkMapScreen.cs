using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.Screens.NetworkMap.Navigation;
using Cybertrap.Screens.NetworkMap.Labels;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// The Network screen (US21): a scrollable, zoomable 2D map of the group, generated from the IT
    /// model. The screen does not load anything: whoever opens it gives the model, the texts, the theme
    /// and the palette state. Hidden, its objects and its camera are switched off; the zoom and the
    /// position are kept.
    /// </summary>
    public sealed class NetworkMapScreen : MonoBehaviour, IShellScreen
    {
        [SerializeField] private Camera _camera;

        private DetailLayers _layers;
        private NetworkMapHud _hud;
        private NetworkMapCameraController _cameraController;

        public bool CapturesKeyboard => false;

        /// <param name="palette">The state of the common palette to paint with: day or crisis.</param>
        public void Show(ItModel model, TextTable texts, UITheme theme, PaletteSet palette)
        {
            NetworkMapSizes sizes = theme.NetworkMapSizes;
            var colors = new MapColors(palette);
            NetworkMapLayout layout = NetworkMapLayoutBuilder.Build(model, NetworkMapThemeSettings.Layout(sizes));
            Font font = Resources.GetBuiltinResource<Font>(NetworkMapConstants.BuiltinFontName);

            var root = new GameObject(nameof(NetworkMapLayout)).transform;
            root.SetParent(transform, false);
            _layers = new DetailLayers(root);
            var painter = new MapPainter(new ShapeSprites(), font, sizes);
            new NetworkMapRenderer(model, new NetworkMapLabels(model, texts), colors, sizes, painter, _layers).Draw(layout);

            _hud = new NetworkMapHud(transform, texts, sizes, colors, font);
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = colors.Background;
            _cameraController = _camera.gameObject.AddComponent<NetworkMapCameraController>();
            _cameraController.LevelChanged += OnLevelChanged;
            _cameraController.Init(_camera, theme.NetworkMapCamera, WorldBounds(layout.Bounds));
        }

        public void OnShow(float coveredTop)
        {
            SetActive(true);
            _camera.rect = new Rect(0f, 0f, 1f, 1f - coveredTop);
            _hud.Fit(coveredTop);
        }

        public void OnHide()
        {
            SetActive(false);
        }

        private void SetActive(bool active)
        {
            gameObject.SetActive(active);
            _camera.gameObject.SetActive(active);
        }

        private void OnDestroy()
        {
            if (_cameraController != null)
            {
                _cameraController.LevelChanged -= OnLevelChanged;
            }
        }

        private void OnLevelChanged(DetailLevel level)
        {
            _layers.Show(level);
            _hud.Show(level);
        }

        private static Rect WorldBounds(MapRect bounds)
        {
            return new Rect(bounds.X, -bounds.Bottom, bounds.Width, bounds.Height);
        }
    }
}
