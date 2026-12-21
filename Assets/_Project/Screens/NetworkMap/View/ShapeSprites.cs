using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// The plain white shapes the map is drawn with, made in code so the prototype needs no image file.
    /// Each sprite is one world unit wide and takes its colour from the theme. Diamonds are rotated squares.
    /// The two textures live as long as the screen and are never destroyed: fine for one screen, but a
    /// screen that is opened and closed again must destroy them, or share one set.
    /// </summary>
    internal sealed class ShapeSprites
    {
        public ShapeSprites()
        {
            Square = ToSprite(MakeTexture(false));
            Circle = ToSprite(MakeTexture(true));
        }

        public Sprite Square { get; }
        public Sprite Circle { get; }

        private static Texture2D MakeTexture(bool round)
        {
            int size = NetworkMapConstants.ShapeTextureSize;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            var pixels = new Color32[size * size];
            float radius = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    pixels[y * size + x] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, Alpha(round, x, y, radius));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        // A one-pixel soft edge keeps the circle smooth without a shader.
        private static byte Alpha(bool round, int x, int y, float radius)
        {
            if (!round)
            {
                return byte.MaxValue;
            }

            float dx = x + 0.5f - radius;
            float dy = y + 0.5f - radius;
            float inside = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy));
            return (byte)(inside * byte.MaxValue);
        }

        private static Sprite ToSprite(Texture2D texture)
        {
            var rect = new Rect(0f, 0f, texture.width, texture.height);
            return Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), texture.width);
        }
    }
}
