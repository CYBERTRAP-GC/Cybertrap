using Cybertrap.Core.Text;
using Cybertrap.Screens.NetworkMap.Navigation;
using Cybertrap.Screens.NetworkMap.Labels;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// The screen overlay of the prototype: the current detail level (top left, as on mock-up 18) and the
    /// controls (bottom left). It is replaced by the shared interface components when they exist.
    /// </summary>
    internal sealed class NetworkMapHud
    {
        private readonly Text _level;
        private readonly TextTable _texts;
        private readonly RectTransform _area;

        public NetworkMapHud(Transform parent, TextTable texts, NetworkMapSizes sizes, MapColors colors, Font font)
        {
            _texts = texts;
            _area = NewArea(NewCanvas(parent, sizes));
            _level = NewLabel(_area, font, sizes, colors, TextAnchor.UpperLeft, Vector2.up);
            Text help = NewLabel(_area, font, sizes, colors, TextAnchor.LowerLeft, Vector2.zero);
            help.text = texts.Get(NetworkMapTextKeys.Help);
        }

        public void Show(DetailLevel level)
        {
            _level.text = _texts.Get(KeyOf(level));
        }

        /// <param name="coveredTop">Share of the window height, from the top, that the labels leave free.</param>
        public void Fit(float coveredTop)
        {
            _area.anchorMax = new Vector2(1f, 1f - coveredTop);
        }

        private static string KeyOf(DetailLevel level)
        {
            switch (level)
            {
                case DetailLevel.Group: return NetworkMapTextKeys.LevelGroup;
                case DetailLevel.Equipment: return NetworkMapTextKeys.LevelEquipment;
                default: return NetworkMapTextKeys.LevelVlan;
            }
        }

        // The canvas scales with the screen, so the HUD takes the same share of a 1080p or a 4K screen.
        private static Transform NewCanvas(Transform parent, NetworkMapSizes sizes)
        {
            var item = new GameObject("Hud");
            item.transform.SetParent(parent, false);
            var canvas = item.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = item.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = sizes.HudReferenceResolution;
            scaler.matchWidthOrHeight = sizes.HudMatchWidthOrHeight;
            return item.transform;
        }

        // The part of the canvas the labels are placed in: all of it until Fit says otherwise.
        private static RectTransform NewArea(Transform canvas)
        {
            var area = new GameObject("Area").AddComponent<RectTransform>();
            area.SetParent(canvas, false);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = Vector2.zero;
            area.offsetMax = Vector2.zero;
            return area;
        }

        // The corner is both the anchor and the pivot, so the label grows away from the screen edge.
        private static Text NewLabel(
            Transform canvas, Font font, NetworkMapSizes sizes, MapColors colors, TextAnchor alignment, Vector2 corner)
        {
            var item = new GameObject(alignment.ToString());
            item.transform.SetParent(canvas, false);
            var rect = item.AddComponent<RectTransform>();
            rect.anchorMin = corner;
            rect.anchorMax = corner;
            rect.pivot = corner;
            float inward = sizes.HudPadding;
            rect.anchoredPosition = new Vector2(inward, corner.y > 0f ? -inward : inward);
            item.AddComponent<Image>().color = colors.HudBackground;

            var label = new GameObject(nameof(Text)).AddComponent<Text>();
            label.transform.SetParent(item.transform, false);
            label.font = font;
            label.fontSize = sizes.HudFontSize;
            label.color = colors.Text;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            FitToText(item, inward);
            return label;
        }

        // The background box follows the size of its text.
        private static void FitToText(GameObject box, float padding)
        {
            int paddingPixels = Mathf.RoundToInt(padding);
            var layout = box.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(paddingPixels, paddingPixels, paddingPixels, paddingPixels);
            var fitter = box.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }
}
