using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.Screens.NetworkMap.Navigation;
using Cybertrap.Screens.NetworkMap.Labels;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// The Network screen (US21): a scrollable, zoomable 2D map of the group, generated from the IT
    /// model. The screen does not load anything: whoever opens it gives the model, the texts, the theme
    /// and the palette state.
    /// </summary>
    public sealed class NetworkMapScreen : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private DetailLayers _layers;
        private NetworkMapHud _hud;
        private NetworkMapCameraController _cameraController;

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
