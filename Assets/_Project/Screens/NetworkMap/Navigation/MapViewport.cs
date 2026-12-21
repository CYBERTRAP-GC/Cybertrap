using System;

namespace Cybertrap.Screens.NetworkMap.Navigation
{
    /// <summary>
    /// The camera rules of the Network screen, in world units and with no Unity type: show the whole
    /// map, zoom around a point that stays under the cursor, pan, and never leave the map or zoom past
    /// the limits. World Y grows upwards.
    /// </summary>
    public sealed class MapViewport
    {
        private readonly float _minX;
        private readonly float _minY;
        private readonly float _maxX;
        private readonly float _maxY;

        public MapViewport(
            float minX, float minY, float maxX, float maxY, float aspect, float fitMargin, float minZoomRatio,
            float maxZoomRatio)
        {
            if (!(aspect > 0f) || !(minZoomRatio > 0f) || !(maxZoomRatio >= minZoomRatio) || !(fitMargin >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(aspect), "Invalid viewport settings.");
            }

            _minX = minX;
            _minY = minY;
            _maxX = maxX;
            _maxY = maxY;
            FitHalfHeight = FitHalfHeightFor(maxX - minX, maxY - minY, aspect, fitMargin);
            MinHalfHeight = FitHalfHeight * minZoomRatio;
            MaxHalfHeight = FitHalfHeight * maxZoomRatio;
        }

        /// <summary>The half height that shows the whole map with its margin.</summary>
        public float FitHalfHeight { get; }

        public float MinHalfHeight { get; }
        public float MaxHalfHeight { get; }

        public ViewState Fit()
        {
            return new ViewState((_minX + _maxX) / 2f, (_minY + _maxY) / 2f, FitHalfHeight);
        }

        /// <summary>1 when the whole map is shown, smaller when closer.</summary>
        public float ZoomRatio(ViewState view)
        {
            return view.HalfHeight / FitHalfHeight;
        }

        /// <summary>Zooms by a factor (above 1 is closer), keeping the anchor point at the same place on screen.</summary>
        public ViewState Zoom(ViewState view, float factor, float anchorX, float anchorY)
        {
            float halfHeight = Clamp(view.HalfHeight / factor, MinHalfHeight, MaxHalfHeight);
            float scale = halfHeight / view.HalfHeight;
            float x = anchorX + (view.CenterX - anchorX) * scale;
            float y = anchorY + (view.CenterY - anchorY) * scale;
            return Keep(new ViewState(x, y, halfHeight));
        }

        public ViewState Pan(ViewState view, float dx, float dy)
        {
            return Keep(new ViewState(view.CenterX + dx, view.CenterY + dy, view.HalfHeight));
        }

        /// <summary>The centre stays over the map, so the player cannot lose it.</summary>
        public ViewState Keep(ViewState view)
        {
            return new ViewState(
                Clamp(view.CenterX, _minX, _maxX), Clamp(view.CenterY, _minY, _maxY),
                Clamp(view.HalfHeight, MinHalfHeight, MaxHalfHeight));
        }

        private static float FitHalfHeightFor(float width, float height, float aspect, float margin)
        {
            float half = Math.Max(height / 2f, width / (2f * aspect)) * (1f + margin);
            return half > 0f ? half : 1f;
        }

        private static float Clamp(float value, float min, float max)
        {
            return value < min ? min : value > max ? max : value;
        }
    }
}
