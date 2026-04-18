using UnityEngine;
using TMPro;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class HUD : MonoBehaviour
    {
        private TextMeshProUGUI _scoreText;
        private TextMeshProUGUI _timeText;
        private TextMeshProUGUI _tpText;
        private TextMeshProUGUI _livesText;
        private TextMeshProUGUI _worldText;

        private void Awake()
        {
            var canvas = UIFactory.CreateCanvas("HUDCanvas", transform, sortOrder: 10);

            var top = UIFactory.CreatePanel(canvas.transform,
                new Vector2(1920, 120), new Vector2(0, -60), new Vector2(0.5f, 1f),
                new Color(0, 0, 0, 0.3f));

            _livesText = UIFactory.CreateText(top, "♥♥♥", 48, ColorPalette.AccentRed,
                new Vector2(0, 0.5f), new Vector2(120, 20), new Vector2(220, 60),
                TMPro.TextAlignmentOptions.Left);

            _tpText = UIFactory.CreateText(top, "TP ×00", 38, Color.white,
                new Vector2(0, 0.5f), new Vector2(120, -30), new Vector2(220, 60),
                TMPro.TextAlignmentOptions.Left);

            _worldText = UIFactory.CreateText(top, "WORLD 1-1\nトイレ王国 はじまりの草原", 34, ColorPalette.AccentYellow,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 110));

            _scoreText = UIFactory.CreateText(top, "SCORE 000000", 40, Color.white,
                new Vector2(1f, 0.5f), new Vector2(-180, 20), new Vector2(340, 60),
                TMPro.TextAlignmentOptions.Right);

            _timeText = UIFactory.CreateText(top, "TIME 300", 40, Color.white,
                new Vector2(1f, 0.5f), new Vector2(-180, -30), new Vector2(340, 60),
                TMPro.TextAlignmentOptions.Right);

            var homeBtn = UIFactory.CreateButton(top, "✕", new Vector2(72, 72),
                new Vector2(1f, 1f), new Vector2(-60, -60), new Color(1, 1, 1, 0.2f), Color.white,
                () => SceneRouter.Instance.GoToTitle());

            // Touch controls for mobile / click test.
            var touch = new GameObject("TouchPad");
            touch.transform.SetParent(transform, false);
            touch.AddComponent<TouchPad>();

            GameEvents.ScoreChanged += UpdateScore;
            GameEvents.LivesChanged += UpdateLives;
            GameEvents.TPChanged += UpdateTP;
            GameEvents.TimeChanged += UpdateTime;

            UpdateScore(GameManager.Instance.Score);
            UpdateLives(GameManager.Instance.Lives);
            UpdateTP(GameManager.Instance.TPCount);
            UpdateTime(GameManager.Instance.TimeRemaining);
        }

        private void OnDestroy()
        {
            GameEvents.ScoreChanged -= UpdateScore;
            GameEvents.LivesChanged -= UpdateLives;
            GameEvents.TPChanged -= UpdateTP;
            GameEvents.TimeChanged -= UpdateTime;
        }

        private void UpdateScore(int v) => _scoreText.text = $"SCORE {v:D6}";
        private void UpdateLives(int v) => _livesText.text = new string('♥', Mathf.Max(0, v));
        private void UpdateTP(int v) => _tpText.text = $"TP ×{v:D2}";
        private void UpdateTime(int v)
        {
            _timeText.text = $"TIME {v:D3}";
            _timeText.color = v <= 30 ? ColorPalette.AccentRed : Color.white;
        }
    }
}
