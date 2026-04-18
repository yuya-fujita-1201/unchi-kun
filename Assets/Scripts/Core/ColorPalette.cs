using UnityEngine;

namespace Unchikun.Core
{
    public static class ColorPalette
    {
        public static readonly Color SkyTop = Hex("#8FDCFF");
        public static readonly Color SkyBottom = Hex("#D6F4FF");
        public static readonly Color Grass = Hex("#7ED957");
        public static readonly Color GrassDark = Hex("#5AB544");
        public static readonly Color Soil = Hex("#A06A3D");
        public static readonly Color SoilDark = Hex("#8A5630");
        public static readonly Color Brick = Hex("#D97938");
        public static readonly Color BrickShade = Hex("#A95A24");
        public static readonly Color QBlock = Hex("#FFC83D");
        public static readonly Color QBlockUsed = Hex("#8B6B3A");
        public static readonly Color PipeBody = Hex("#3FAE4B");
        public static readonly Color PipeShade = Hex("#22822E");
        public static readonly Color Outline = Hex("#2A1A0A");
        public static readonly Color AccentRed = Hex("#FF4B4B");
        public static readonly Color AccentYellow = Hex("#FFD24B");
        public static readonly Color Water = Hex("#6BC8FF");
        public static readonly Color JoyConLeft = Hex("#00C3E3");
        public static readonly Color JoyConRight = Hex("#FF3C5C");
        public static readonly Color FlyBody = Hex("#6E4F3A");
        public static readonly Color FlyWing = Hex("#D9D9D9");
        public static readonly Color BrushBody = Hex("#F3F3F3");
        public static readonly Color BrushHandle = Hex("#4AA8FF");
        public static readonly Color TPRoll = Hex("#FFFFFF");
        public static readonly Color TPCore = Hex("#B38B52");
        public static readonly Color Washlet = Hex("#E8F4FF");
        public static readonly Color WashletBlue = Hex("#4AA8FF");
        public static readonly Color StarYellow = Hex("#FFD84B");
        public static readonly Color FlagPole = Hex("#BFAF9F");
        public static readonly Color FlagCloth = Hex("#FF4B4B");
        public static readonly Color CloudWhite = Hex("#FFFFFF");
        public static readonly Color HillGreen = Hex("#89D86B");
        public static readonly Color SunYellow = Hex("#FFE76B");

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var c)) return c;
            return Color.magenta;
        }
    }
}
