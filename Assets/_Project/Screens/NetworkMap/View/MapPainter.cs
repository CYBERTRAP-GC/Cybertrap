using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// Draws boxes, shapes, lines and texts with sprites and text meshes. One object per site, VLAN,
    /// device or host block, never one per host.
    /// </summary>
    internal sealed class MapPainter
    {
        private readonly ShapeSprites _sprites;
        private readonly Font _font;
        private readonly NetworkMapSizes _sizes;

        public MapPainter(ShapeSprites sprites, Font font, NetworkMapSizes sizes)
        {
            _sprites = sprites;
            _font = font;
            _sizes = sizes;
        }

        public void Box(Transform parent, MapRect rect, Color fill, Color border, int order)
        {
            Fill(parent, rect, border, order + NetworkMapConstants.BorderOrderOffset);
            float inset = _sizes.BorderWidth;
            var inner = new MapRect(rect.X + inset, rect.Y + inset, rect.Width - 2 * inset, rect.Height - 2 * inset);
            Fill(parent, inner, fill, order);
        }

        public void Fill(Transform parent, MapRect rect, Color color, int order)
        {
            Vector3 center = MapCoordinates.ToWorld(rect.Center);
            Sprite(parent, _sprites.Square, center, new Vector2(rect.Width, rect.Height), 0f, color, order);
        }

        public void Shape(Transform parent, bool round, Vector3 center, float size, float angle, Color color, int order)
        {
            Sprite shape = round ? _sprites.Circle : _sprites.Square;
            Sprite(parent, shape, center, new Vector2(size, size), angle, color, order);
        }

        public void Line(Transform parent, Vector3 from, Vector3 to, float width, Color color, int order)
        {
            Vector3 along = to - from;
            float angle = Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
            Sprite(parent, _sprites.Square, (from + to) / 2f, new Vector2(along.magnitude, width), angle, color, order);
        }

        // One GameObject per dash: fine for the few VPN links of the prototype. To be replaced by one
        // mesh or a dashed line shader when the lines are routed properly.
        public void DashedLine(Transform parent, Vector3 from, Vector3 to, float width, Color color, int order)
        {
            float length = Vector3.Distance(from, to);
            float period = _sizes.VpnDashLength + _sizes.VpnDashGap;
            Vector3 direction = (to - from).normalized;
            for (float start = 0f; start < length; start += period)
            {
                float end = Mathf.Min(start + _sizes.VpnDashLength, length);
                Line(parent, from + direction * start, from + direction * end, width, color, order);
            }
        }

        public void Text(Transform parent, string text, Vector3 position, float height, Color color, TextAnchor anchor)
        {
            var item = new GameObject(text);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            var mesh = item.AddComponent<TextMesh>();
            mesh.font = _font;
            mesh.text = text;
            mesh.fontSize = _sizes.FontRasterSize;
            mesh.characterSize = height * NetworkMapConstants.TextMeshPointsPerUnit / _sizes.FontRasterSize;
            mesh.anchor = anchor;
            mesh.color = color;
            var renderer = item.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = _font.material;
            renderer.sortingOrder = NetworkMapConstants.TextOrder;
        }

        private void Sprite(Transform parent, Sprite sprite, Vector3 center, Vector2 size, float angle, Color color, int order)
        {
            var item = new GameObject(sprite.name);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = center;
            item.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            item.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = item.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = order;
        }
    }
}
