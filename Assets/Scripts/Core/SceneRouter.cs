using System.Collections;
using UnityEngine;
using Unchikun.UI;
using Unchikun.Level;

namespace Unchikun.Core
{
    public enum GameState { Title, Tutorial, Game, ResultWin, ResultLose }

    /// <summary>
    /// Switches between Title / Tutorial / Game / Result by instantiating and
    /// tearing down lightweight UI + world containers.
    /// </summary>
    public class SceneRouter : MonoBehaviour
    {
        public static SceneRouter Instance { get; private set; }

        public GameState Current { get; private set; }

        private GameObject _currentRoot;
        private bool _goalCelebration;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            GameEvents.GoalReached += HandleGoal;
            GameEvents.PlayerDied += HandleDied;
        }

        private void OnDestroy()
        {
            GameEvents.GoalReached -= HandleGoal;
            GameEvents.PlayerDied -= HandleDied;
        }

        public void GoToTitle() => SwitchTo(GameState.Title);
        public void GoToTutorial() => SwitchTo(GameState.Tutorial);
        public void StartGame() => SwitchTo(GameState.Game);

        private void SwitchTo(GameState state)
        {
            if (_currentRoot != null) Destroy(_currentRoot);
            Current = state;
            _goalCelebration = false;

            if (state != GameState.Game) ResetCameraToDefault();

            var root = new GameObject($"Scene_{state}");
            _currentRoot = root;

            switch (state)
            {
                case GameState.Title:
                    GameManager.Instance.StopGame();
                    var titleGO = new GameObject("TitleUI");
                    titleGO.transform.SetParent(root.transform, false);
                    titleGO.AddComponent<TitleUI>();
                    break;

                case GameState.Tutorial:
                    GameManager.Instance.StopGame();
                    var tutGO = new GameObject("TutorialUI");
                    tutGO.transform.SetParent(root.transform, false);
                    tutGO.AddComponent<TutorialUI>();
                    break;

                case GameState.Game:
                    GameManager.Instance.StartGame();
                    var levelGO = new GameObject("Level");
                    levelGO.transform.SetParent(root.transform, false);
                    var loader = levelGO.AddComponent<LevelLoader>();
                    loader.LevelResource = "Levels/World1-1";

                    var hudGO = new GameObject("HUD");
                    hudGO.transform.SetParent(root.transform, false);
                    hudGO.AddComponent<HUD>();
                    break;

                case GameState.ResultWin:
                case GameState.ResultLose:
                    GameManager.Instance.StopGame();
                    var resGO = new GameObject("ResultUI");
                    resGO.transform.SetParent(root.transform, false);
                    var ui = resGO.AddComponent<ResultUI>();
                    ui.IsWin = state == GameState.ResultWin;
                    break;
            }
        }

        private void HandleGoal()
        {
            if (_goalCelebration) return;
            _goalCelebration = true;
            StartCoroutine(DelayedResult(GameState.ResultWin, 1.5f));
        }

        private void HandleDied()
        {
            StartCoroutine(DelayedResult(GameState.ResultLose, 1.2f));
        }

        private IEnumerator DelayedResult(GameState next, float wait)
        {
            yield return new WaitForSeconds(wait);
            SwitchTo(next);
        }

        private void ResetCameraToDefault()
        {
            var cam = Camera.main;
            if (cam == null) return;
            var follow = cam.GetComponent<Unchikun.Level.CameraFollow>();
            if (follow != null) follow.enabled = false;
            cam.transform.position = new Vector3(0, 0, -10f);
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.backgroundColor = ColorPalette.SkyBottom;
        }
    }
}
