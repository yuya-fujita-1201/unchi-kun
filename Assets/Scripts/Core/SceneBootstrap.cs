using UnityEngine;

namespace Unchikun.Core
{
    /// <summary>
    /// Entry point attached to the single GameObject of Bootstrap.unity.
    /// Constructs the persistent managers and hands control to SceneRouter.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class SceneBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            Physics2D.gravity = new Vector2(0, GameConfig.Gravity);

            EnsureComponent<GameManager>("GameManager");
            EnsureComponent<AudioManager>("AudioManager");
            EnsureComponent<InputReader>("InputReader");
            EnsureMainCamera();
            var router = EnsureComponent<SceneRouter>("SceneRouter");

            router.GoToTitle();
        }

        private void EnsureMainCamera()
        {
            if (Camera.main != null) return;
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0, 0, -10);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColorPalette.SkyBottom;
            cam.nearClipPlane = -20f;
            cam.farClipPlane = 100f;
            go.AddComponent<AudioListener>();
            DontDestroyOnLoad(go);
        }

        private T EnsureComponent<T>(string objName) where T : Component
        {
            var existing = FindAnyObjectByType<T>();
            if (existing != null) return existing;
            var go = new GameObject(objName);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
