#if UNITY_EDITOR
using UnityEditor;

namespace Unchikun.Editor
{
    /// <summary>
    /// Forces a 48 PPU import on SVGs placed under Assets/Resources/Art so that
    /// a 48x48 viewBox SVG becomes a 1x1 world-unit sprite (matching game tiles).
    /// Uses reflection so the script compiles even when com.unity.vectorgraphics
    /// is not yet resolved in the Package Manager.
    /// </summary>
    public class SVGImportSetup : AssetPostprocessor
    {
        private const float TargetPPU = 48f;

        private void OnPreprocessAsset()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/")) return;
            if (!assetPath.EndsWith(".svg")) return;
            var importer = assetImporter;
            if (importer == null) return;
            if (importer.GetType().Name != "SVGImporter") return;

            var t = importer.GetType();
            TrySetProperty(importer, t, "SvgPixelsPerUnit", TargetPPU);
            TrySetProperty(importer, t, "GradientResolution", (ushort)128);
            TrySetProperty(importer, t, "TessellationStepDistance", 100f);
            TrySetProperty(importer, t, "Alignment", 1); // Center pivot
        }

        private static void TrySetProperty(object target, System.Type t, string name, object value)
        {
            var prop = t.GetProperty(name);
            if (prop != null && prop.CanWrite) { prop.SetValue(target, value); return; }
            var field = t.GetField(name);
            if (field != null) field.SetValue(target, value);
        }
    }
}
#endif
