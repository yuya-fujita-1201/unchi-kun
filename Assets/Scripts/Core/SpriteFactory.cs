using System.Collections.Generic;
using UnityEngine;

namespace Unchikun.Core
{
    /// <summary>
    /// Generates picture-book-style primitive sprites at runtime so the project
    /// runs without pre-authored art for tiles / enemies / items. Player
    /// character uses imported PNGs from Resources/Characters.
    /// </summary>
    public static class SpriteFactory
    {
        private const int PPU = GameConfig.PixelsPerUnit;
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private static Sprite Get(string key, int w, int h, System.Action<Texture2D> painter)
        {
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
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

        // ----- drawing helpers -----

        public static void FillRect(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            int W = tex.width, H = tex.height;
            int x0 = Mathf.Max(0, x), y0 = Mathf.Max(0, y);
            int x1 = Mathf.Min(W, x + w), y1 = Mathf.Min(H, y + h);
            for (int j = y0; j < y1; j++)
                for (int i = x0; i < x1; i++)
                    tex.SetPixel(i, j, c);
        }

        public static void Outline(Texture2D tex, int x, int y, int w, int h, int thickness, Color c)
        {
            FillRect(tex, x, y, w, thickness, c);
            FillRect(tex, x, y + h - thickness, w, thickness, c);
            FillRect(tex, x, y, thickness, h, c);
            FillRect(tex, x + w - thickness, y, thickness, h, c);
        }

        public static void FillCircle(Texture2D tex, int cx, int cy, int r, Color c)
        {
            int W = tex.width, H = tex.height;
            for (int j = Mathf.Max(0, cy - r); j <= Mathf.Min(H - 1, cy + r); j++)
                for (int i = Mathf.Max(0, cx - r); i <= Mathf.Min(W - 1, cx + r); i++)
                {
                    int dx = i - cx, dy = j - cy;
                    if (dx * dx + dy * dy <= r * r) tex.SetPixel(i, j, c);
                }
        }

        public static void OutlineCircle(Texture2D tex, int cx, int cy, int r, int thickness, Color c)
        {
            int rIn = r - thickness;
            int W = tex.width, H = tex.height;
            for (int j = Mathf.Max(0, cy - r); j <= Mathf.Min(H - 1, cy + r); j++)
                for (int i = Mathf.Max(0, cx - r); i <= Mathf.Min(W - 1, cx + r); i++)
                {
                    int dx = i - cx, dy = j - cy;
                    int d2 = dx * dx + dy * dy;
                    if (d2 <= r * r && d2 >= rIn * rIn) tex.SetPixel(i, j, c);
                }
        }

        // ----- tiles (1 unit = 48px) -----

        public static Sprite Ground() => Get("ground", 48, 48, tex =>
        {
            FillRect(tex, 0, 0, 48, 36, ColorPalette.Soil);
            FillRect(tex, 0, 30, 48, 14, ColorPalette.Grass);
            FillRect(tex, 0, 28, 48, 3, ColorPalette.GrassDark);
            // soil tufts
            for (int i = 4; i < 48; i += 9) FillRect(tex, i, 6, 3, 3, ColorPalette.SoilDark);
            Outline(tex, 0, 0, 48, 48, 3, ColorPalette.Outline);
        });

        public static Sprite Brick() => Get("brick", 48, 48, tex =>
        {
            FillRect(tex, 0, 0, 48, 48, ColorPalette.Brick);
            FillRect(tex, 0, 23, 48, 2, ColorPalette.BrickShade);
            FillRect(tex, 12, 25, 2, 22, ColorPalette.BrickShade);
            FillRect(tex, 36, 1, 2, 22, ColorPalette.BrickShade);
            Outline(tex, 0, 0, 48, 48, 3, ColorPalette.Outline);
        });

        public static Sprite QBlock(bool used = false) => Get(used ? "qblock-used" : "qblock", 48, 48, tex =>
        {
            var body = used ? ColorPalette.QBlockUsed : ColorPalette.QBlock;
            FillRect(tex, 0, 0, 48, 48, body);
            if (!used)
            {
                // question mark (pixel shape)
                FillRect(tex, 18, 30, 12, 4, ColorPalette.Outline);
                FillRect(tex, 18, 30, 4, 8, ColorPalette.Outline);
                FillRect(tex, 26, 26, 4, 8, ColorPalette.Outline);
                FillRect(tex, 22, 22, 8, 4, ColorPalette.Outline);
                FillRect(tex, 22, 14, 4, 8, ColorPalette.Outline);
                FillRect(tex, 22, 8, 4, 4, ColorPalette.Outline);
            }
            Outline(tex, 0, 0, 48, 48, 3, ColorPalette.Outline);
        });

        public static Sprite PipeTop() => Get("pipe-top", 96, 48, tex =>
        {
            FillRect(tex, 0, 0, 96, 48, ColorPalette.PipeBody);
            FillRect(tex, 0, 6, 96, 3, ColorPalette.PipeShade);
            FillRect(tex, 6, 0, 3, 48, ColorPalette.PipeShade);
            Outline(tex, 0, 0, 96, 48, 3, ColorPalette.Outline);
        });

        public static Sprite PipeBody() => Get("pipe-body", 72, 48, tex =>
        {
            FillRect(tex, 0, 0, 72, 48, ColorPalette.PipeBody);
            FillRect(tex, 6, 0, 3, 48, ColorPalette.PipeShade);
            Outline(tex, 0, 0, 72, 48, 3, ColorPalette.Outline);
        });

        // ----- items -----

        public static Sprite TPRoll() => Get("tp-roll", 36, 36, tex =>
        {
            FillCircle(tex, 18, 18, 16, ColorPalette.TPRoll);
            FillCircle(tex, 18, 18, 6, ColorPalette.TPCore);
            OutlineCircle(tex, 18, 18, 16, 3, ColorPalette.Outline);
        });

        public static Sprite Washlet() => Get("washlet", 44, 44, tex =>
        {
            FillRect(tex, 4, 8, 36, 24, ColorPalette.Washlet);
            FillRect(tex, 10, 28, 24, 6, ColorPalette.WashletBlue);
            FillCircle(tex, 22, 20, 5, ColorPalette.WashletBlue);
            Outline(tex, 4, 8, 36, 24, 3, ColorPalette.Outline);
        });

        public static Sprite Star() => Get("star", 44, 44, tex =>
        {
            // 5-pointed star approximation via overlapping diamonds
            FillCircle(tex, 22, 22, 14, ColorPalette.StarYellow);
            FillRect(tex, 20, 4, 4, 36, ColorPalette.StarYellow);
            FillRect(tex, 4, 20, 36, 4, ColorPalette.StarYellow);
            FillRect(tex, 8, 8, 28, 28, ColorPalette.StarYellow);
            OutlineCircle(tex, 22, 22, 18, 3, ColorPalette.Outline);
        });

        // ----- enemies -----

        public static Sprite FlyEnemy() => Get("fly", 48, 40, tex =>
        {
            FillCircle(tex, 24, 18, 12, ColorPalette.FlyBody);
            FillCircle(tex, 10, 26, 7, ColorPalette.FlyWing);
            FillCircle(tex, 38, 26, 7, ColorPalette.FlyWing);
            FillCircle(tex, 20, 22, 2, Color.white);
            FillCircle(tex, 28, 22, 2, Color.white);
            FillCircle(tex, 20, 22, 1, ColorPalette.Outline);
            FillCircle(tex, 28, 22, 1, ColorPalette.Outline);
            OutlineCircle(tex, 24, 18, 12, 3, ColorPalette.Outline);
        });

        public static Sprite BrushEnemy() => Get("brush", 44, 52, tex =>
        {
            FillRect(tex, 12, 30, 20, 18, ColorPalette.BrushBody);
            // bristles
            for (int x = 6; x < 38; x += 4) FillRect(tex, x, 44, 2, 6, ColorPalette.BrushBody);
            FillRect(tex, 20, 6, 4, 28, ColorPalette.BrushHandle);
            FillCircle(tex, 22, 4, 4, ColorPalette.BrushHandle);
            Outline(tex, 12, 30, 20, 18, 3, ColorPalette.Outline);
        });

        // ----- decor -----

        public static Sprite Cloud() => Get("cloud", 72, 36, tex =>
        {
            FillCircle(tex, 20, 18, 14, ColorPalette.CloudWhite);
            FillCircle(tex, 38, 20, 16, ColorPalette.CloudWhite);
            FillCircle(tex, 54, 16, 12, ColorPalette.CloudWhite);
            OutlineCircle(tex, 38, 20, 16, 3, ColorPalette.Outline);
        });

        public static Sprite Hill() => Get("hill", 128, 64, tex =>
        {
            FillCircle(tex, 64, 8, 60, ColorPalette.HillGreen);
            OutlineCircle(tex, 64, 8, 60, 3, ColorPalette.Outline);
        });

        public static Sprite Sun() => Get("sun", 96, 96, tex =>
        {
            FillCircle(tex, 48, 48, 28, ColorPalette.SunYellow);
            OutlineCircle(tex, 48, 48, 28, 3, ColorPalette.Outline);
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4f;
                int rx = 48 + Mathf.RoundToInt(Mathf.Cos(a) * 38f);
                int ry = 48 + Mathf.RoundToInt(Mathf.Sin(a) * 38f);
                FillCircle(tex, rx, ry, 4, ColorPalette.SunYellow);
            }
        });

        public static Sprite Flag() => Get("flag", 48, 128, tex =>
        {
            FillRect(tex, 22, 0, 4, 128, ColorPalette.FlagPole);
            FillRect(tex, 0, 104, 26, 22, ColorPalette.FlagCloth);
            Outline(tex, 22, 0, 4, 128, 2, ColorPalette.Outline);
            Outline(tex, 0, 104, 26, 22, 2, ColorPalette.Outline);
        });

        public static Sprite Shield() => Get("shield", 80, 80, tex =>
        {
            var c = ColorPalette.Water;
            c.a = 0.5f;
            OutlineCircle(tex, 40, 40, 38, 6, c);
            c.a = 0.25f;
            FillCircle(tex, 40, 40, 32, c);
        });

        public static Sprite Solid(int w, int h, Color color) => Get($"solid-{w}x{h}-{(uint)color.GetHashCode()}", w, h, tex =>
        {
            FillRect(tex, 0, 0, w, h, color);
        });

        /// <summary>1×1 unit solid sprite (48×48 px at PPU). Scale it with transform to cover any area without 9-slice.</summary>
        public static Sprite SolidUnit(Color color) => Get($"solid-unit-{(uint)color.GetHashCode()}", PPU, PPU, tex =>
        {
            FillRect(tex, 0, 0, PPU, PPU, color);
        });

        public static Sprite SolidOutlined(int w, int h, Color fill, Color outline, int thick = 3) =>
            Get($"solid-ol-{w}x{h}-{(uint)fill.GetHashCode()}-{(uint)outline.GetHashCode()}", w, h, tex =>
            {
                FillRect(tex, 0, 0, w, h, fill);
                Outline(tex, 0, 0, w, h, thick, outline);
            });

        public static Sprite PlayerSprite(int index)
        {
            var tex = Resources.Load<Texture2D>($"Characters/unchi_0{Mathf.Clamp(index, 1, 5)}");
            if (tex == null) return null;
            string key = $"player-{index}-{tex.width}x{tex.height}";
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;
            tex.filterMode = FilterMode.Bilinear;
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f), Mathf.Max(tex.width, tex.height) / 1.3f);
            sprite.name = key;
            _cache[key] = sprite;
            return sprite;
        }
    }
}
