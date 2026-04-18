#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unchikun.Core;

namespace Unchikun.Editor
{
    /// <summary>
    /// On first editor load, create Assets/Scenes/Bootstrap.unity with the
    /// SceneBootstrap entry component and register it as the only build scene.
    /// Keeps the repo free of hand-written .unity YAML.
    /// </summary>
    [InitializeOnLoad]
    public static class InitialSceneSetup
    {
        private const string ScenesDir = "Assets/Scenes";
        private const string BootstrapPath = "Assets/Scenes/Bootstrap.unity";

        static InitialSceneSetup()
        {
            if (Application.isBatchMode) EnsureBootstrap();
            else EditorApplication.delayCall += EnsureBootstrap;
        }

        private static void EnsureBootstrap()
        {
            if (!AssetDatabase.IsValidFolder(ScenesDir))
            {
                Directory.CreateDirectory(ScenesDir);
                AssetDatabase.Refresh();
            }

            if (!File.Exists(BootstrapPath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                scene.name = "Bootstrap";

                var bootstrap = new GameObject("SceneBootstrap");
                bootstrap.AddComponent<SceneBootstrap>();

                EditorSceneManager.SaveScene(scene, BootstrapPath);
                AssetDatabase.Refresh();
                Debug.Log("[Unchikun] Bootstrap.unity generated.");
            }

            RegisterInBuildSettings();

            if (!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                var active = EditorSceneManager.GetActiveScene();
                if (string.IsNullOrEmpty(active.path) ||
                    active.name.StartsWith("Untitled") ||
                    active.name == "SampleScene")
                {
                    EditorSceneManager.OpenScene(BootstrapPath, OpenSceneMode.Single);
                    Debug.Log("[Unchikun] Bootstrap.unity opened automatically.");
                }
            }
        }

        private static void RegisterInBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool found = false;
            foreach (var s in list) if (s.path == BootstrapPath) { found = true; break; }
            if (!found)
            {
                list.Insert(0, new EditorBuildSettingsScene(BootstrapPath, true));
                EditorBuildSettings.scenes = list.ToArray();
                Debug.Log("[Unchikun] Bootstrap.unity registered in build settings.");
            }
        }
    }
}
#endif
