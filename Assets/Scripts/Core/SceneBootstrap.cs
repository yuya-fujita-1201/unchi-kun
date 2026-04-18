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
            var router = EnsureComponent<SceneRouter>("SceneRouter");

            router.GoToTitle();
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
