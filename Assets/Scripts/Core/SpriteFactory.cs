using System.Collections.Generic;
using UnityEngine;

namespace Unchikun.Core
{
    /// <summary>
    /// Loads SVG sprites authored in Assets/Resources/Art (imported via com.unity.vectorgraphics).
    /// Falls back to programmatic primitives only for generic solid quads and player frames.
    /// </summary>
    public static class SpriteFactory
    {
        private const int PPU = GameConfig.PixelsPerUnit;
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private static Sprite LoadResource(string path)
        {
            if (_cache.TryGetValue(path, out var cached) && cached != null) return cached;
            var s = Resources.Load<Sprite>(path);
            if (s == null) Debug.LogWarning($"[SpriteFactory] Sprite not found at Resources/{path}");
            _cache[path] = s;
            return s;
        }

        // ---- Tiles ----
        public static Sprite Ground() => LoadResource("Art/Ground");
        public static Sprite Brick() => LoadResource("Art/Brick");
        public static Sprite QBlock(bool used = false) => used ? LoadResource("Art/QBlockUsed") : LoadResource("Art/QBlock");
        public static Sprite PipeTop() => LoadResource("Art/Pipe");
        public static Sprite PipeBody() => LoadResource("Art/PipeBody");

        // ---- Items ----
        public static Sprite TPRoll() => LoadResource("Art/TPRoll");
        public static Sprite Washlet() => LoadResource("Art/Washlet");
        public static Sprite Star() => LoadResource("Art/Star");

        // ---- Enemies ----
        public static Sprite FlyEnemy() => LoadResource("Art/FlyEnemy");
        public static Sprite BrushEnemy() => LoadResource("Art/BrushEnemy");
        public static Sprite SoapSpill() => LoadResource("Art/SoapSpill");

        // ---- World decor ----
        public static Sprite Cloud() => LoadResource("Art/Cloud");
        public static Sprite Hill() => LoadResource("Art/Hill");
        public static Sprite Sun() => LoadResource("Art/Sun");
        public static Sprite Flag() => LoadResource("Art/Flag");

        // ---- HUD / effects ----
        public static Sprite Heart(bool filled = true) => filled ? LoadResource("Art/Heart") : LoadResource("Art/HeartEmpty");
        public static Sprite Shield() => LoadResource("Art/BubbleShield");

        // ---- Programmatic primitives kept for backgrounds ----

        private static Sprite GetOrDraw(string key, int w, int h, System.Action<Texture2D> painter)
        {
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            var clear = new Color(0, 0, 0, 0);
            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;
            tex.SetPixels(pixels);
            painter(tex);
            tex.Apply(false, false);
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), PPU);
            sprite.name = key;
            _cache[key] = sprite;
            return sprite;
        }

        private static void FillRect(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            int W = tex.width, H = tex.height;
            int x0 = Mathf.Max(0, x), y0 = Mathf.Max(0, y);
            int x1 = Mathf.Min(W, x + w), y1 = Mathf.Min(H, y + h);
            for (int j = y0; j < y1; j++)
                for (int i = x0; i < x1; i++)
                    tex.SetPixel(i, j, c);
        }

        public static Sprite Solid(int w, int h, Color color) => GetOrDraw(
            $"solid-{w}x{h}-{(uint)color.GetHashCode()}", w, h,
            tex => FillRect(tex, 0, 0, w, h, color));

        public static Sprite SolidUnit(Color color) => GetOrDraw(
            $"solid-unit-{(uint)color.GetHashCode()}", PPU, PPU,
            tex => FillRect(tex, 0, 0, PPU, PPU, color));

        public static Sprite SolidOutlined(int w, int h, Color fill, Color outline, int thick = 3) => GetOrDraw(
            $"solid-ol-{w}x{h}-{(uint)fill.GetHashCode()}-{(uint)outline.GetHashCode()}", w, h, tex =>
            {
                FillRect(tex, 0, 0, w, h, fill);
                FillRect(tex, 0, 0, w, thick, outline);
                FillRect(tex, 0, h - thick, w, thick, outline);
                FillRect(tex, 0, 0, thick, h, outline);
                FillRect(tex, w - thick, 0, thick, h, outline);
            });

        // ---- Player (PNG assets in Resources/Characters) ----

        public static Sprite PlayerSprite(int index)
        {
            int idx = Mathf.Clamp(index, 1, 5);
            string key = $"player-{idx}";
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var sprite = Resources.Load<Sprite>($"Characters/unchi_0{idx}");
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>($"Characters/unchi_0{idx}");
                if (tex == null)
                {
                    Debug.LogWarning($"[SpriteFactory] unchi_0{idx} not found");
                    return null;
                }
                tex.filterMode = FilterMode.Bilinear;
                sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f), Mathf.Max(tex.width, tex.height) / 1.3f);
                sprite.name = key;
            }
            _cache[key] = sprite;
            return sprite;
        }
    }
}
