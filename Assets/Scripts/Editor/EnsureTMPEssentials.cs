#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Unchikun.Editor
{
    /// <summary>
    /// TextMeshPro needs its Essential Resources (default font + shader) imported
    /// before TMP outlines or fonts render. Without them, setting outlineColor
    /// throws ArgumentNullException because fontSharedMaterial is null.
    /// This imports them silently on first Editor launch.
    /// </summary>
    [InitializeOnLoad]
    public static class EnsureTMPEssentials
    {
        private const string MarkerFolder = "Assets/TextMesh Pro";

        static EnsureTMPEssentials()
        {
            EditorApplication.delayCall += Ensure;
        }

        private static void Ensure()
        {
            if (AssetDatabase.IsValidFolder(MarkerFolder)) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isPlaying)
            {
                // Can't import packages while Playing; try again when Play stops.
                EditorApplication.playModeStateChanged += OnPlayModeChanged;
                return;
            }

            string path = FindPackageResource();
            if (path == null)
            {
                Debug.LogWarning("[Unchikun] TMP Essential Resources package not found; outlines will be skipped at runtime.");
                return;
            }

            Debug.Log($"[Unchikun] Importing TMP Essential Resources from {path}");
            AssetDatabase.ImportPackage(path, false);
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.playModeStateChanged -= OnPlayModeChanged;
                EditorApplication.delayCall += Ensure;
            }
        }

        private static string FindPackageResource()
        {
            string[] candidates = new[]
            {
                "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
                "Library/PackageCache/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
                "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage",
            };
            foreach (var c in candidates) if (File.Exists(c)) return c;

            // Fallback: wildcard search under Library/PackageCache/com.unity.ugui*
            string cache = "Library/PackageCache";
            if (Directory.Exists(cache))
            {
                foreach (var dir in Directory.GetDirectories(cache))
                {
                    if (!Path.GetFileName(dir).StartsWith("com.unity.ugui")) continue;
                    string p = Path.Combine(dir, "Package Resources", "TMP Essential Resources.unitypackage");
                    if (File.Exists(p)) return p;
                }
            }
            return null;
        }
    }
}
#endif
