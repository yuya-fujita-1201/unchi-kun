using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class HUD : MonoBehaviour
    {
        private TextMeshProUGUI _scoreText;
        private TextMeshProUGUI _timeText;
        private TextMeshProUGUI _tpText;
        private Transform _heartsContainer;

        private void Awake()
        {
            var canvas = UIFactory.CreateCanvas("HUDCanvas", transform, sortOrder: 10);

            // Gradient band (single darkish strip)
            var band = UIFactory.CreatePanel(canvas.transform, new Vector2(1920, 120),
                new Vector2(0, -60), new Vector2(0.5f, 1f), new Color(0, 0, 0, 0.32f));

            // --- Left: Lives + TP ---
            var leftGO = new GameObject("HudLeft", typeof(RectTransform));
            leftGO.transform.SetParent(canvas.transform, false);
            var leftRT = leftGO.GetComponent<RectTransform>();
            leftRT.anchorMin = leftRT.anchorMax = new Vector2(0, 1);
            leftRT.pivot = new Vector2(0, 1);
            leftRT.sizeDelta = new Vector2(320, 120);
            leftRT.anchoredPosition = new Vector2(30, -20);

            var livesBlock = CreateHudBlock(leftRT, new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(160, 74), "LIVES");
            var hearts = new GameObject("Hearts", typeof(RectTransform));
            hearts.transform.SetParent(livesBlock, false);
            var heartsRT = hearts.GetComponent<RectTransform>();
            heartsRT.anchorMin = heartsRT.anchorMax = new Vector2(0, 0);
            heartsRT.pivot = new Vector2(0, 0.5f);
            heartsRT.anchoredPosition = new Vector2(10, 18);
            heartsRT.sizeDelta = new Vector2(140, 40);
            var layout = hearts.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 4;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            _heartsContainer = hearts.transform;

            var tpBlock = CreateHudBlock(leftRT, new Vector2(0, 0), new Vector2(170, 0),
                new Vector2(150, 74), "TP");
            var tpNum = UIFactory.CreateText(tpBlock, "×00", 28, Color.white,
                new Vector2(0, 0), new Vector2(10, 18), new Vector2(130, 40),
                TextAlignmentOptions.Left);
            _tpText = tpNum;

            // --- Center: World + subtitle ---
            var center = UIFactory.CreatePanel(canvas.transform, new Vector2(360, 76),
                new Vector2(0, -50), new Vector2(0.5f, 1f),
                new Color(1f, 1f, 1f, 0.92f));
            UIFactory.CreateText(center, "WORLD 1-1", 28, ColorPalette.Hex("#D97938"),
                new Vector2(0.5f, 0.7f), Vector2.zero, new Vector2(340, 34));
            UIFactory.CreateText(center, "トイレ王国 はじまりの草原", 18, ColorPalette.Outline,
                new Vector2(0.5f, 0.3f), Vector2.zero, new Vector2(340, 26));

            // --- Right: Score + Time + Home ---
            var rightGO = new GameObject("HudRight", typeof(RectTransform));
            rightGO.transform.SetParent(canvas.transform, false);
            var rightRT = rightGO.GetComponent<RectTransform>();
            rightRT.anchorMin = rightRT.anchorMax = new Vector2(1, 1);
            rightRT.pivot = new Vector2(1, 1);
            rightRT.sizeDelta = new Vector2(460, 90);
            rightRT.anchoredPosition = new Vector2(-30, -20);

            var scoreBlock = CreateHudBlock(rightRT, new Vector2(1, 0), new Vector2(-240, 0),
                new Vector2(210, 74), "SCORE");
            _scoreText = UIFactory.CreateText(scoreBlock, "000000", 28, Color.white,
                new Vector2(1f, 0), new Vector2(-14, 18), new Vector2(190, 40),
                TextAlignmentOptions.Right);

            var timeBlock = CreateHudBlock(rightRT, new Vector2(1, 0), new Vector2(-20, 0),
                new Vector2(170, 74), "TIME");
            _timeText = UIFactory.CreateText(timeBlock, "300", 28, Color.white,
                new Vector2(1f, 0), new Vector2(-14, 18), new Vector2(150, 40),
                TextAlignmentOptions.Right);

            var home = UIFactory.CreateButton(rightRT, "✕", new Vector2(54, 54),
                new Vector2(1, 1), new Vector2(-22, -42), ColorPalette.Hex("#FF4B4B"), Color.white,
                () => SceneRouter.Instance.GoToTitle());
            var homeImg = home.GetComponent<Image>();
            if (homeImg != null) homeImg.color = ColorPalette.Hex("#FF4B4B");

            // Touch controls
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

        private Transform CreateHudBlock(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string label)
        {
            var p = UIFactory.CreatePanel(parent, size, pos, anchor, new Color(42/255f, 26/255f, 10/255f, 0.82f));
            var lbl = UIFactory.CreateText(p, label, 14, ColorPalette.Hex("#FFD24B"),
                new Vector2(0.5f, 1f), new Vector2(0, -12), new Vector2(size.x - 10, 18));
            lbl.fontStyle = FontStyles.Bold;
            return p;
        }

        private void OnDestroy()
        {
            GameEvents.ScoreChanged -= UpdateScore;
            GameEvents.LivesChanged -= UpdateLives;
            GameEvents.TPChanged -= UpdateTP;
            GameEvents.TimeChanged -= UpdateTime;
        }

        private void UpdateScore(int v) => _scoreText.text = v.ToString("D6");
        private void UpdateTP(int v) => _tpText.text = $"×{v:D2}";

        private void UpdateLives(int v)
        {
            if (_heartsContainer == null) return;
            foreach (Transform c in _heartsContainer) Destroy(c.gameObject);
            for (int i = 0; i < GameConfig.StartLives; i++)
            {
                var h = new GameObject($"Heart{i}", typeof(RectTransform));
                h.transform.SetParent(_heartsContainer, false);
                h.GetComponent<RectTransform>().sizeDelta = new Vector2(36, 36);
                var img = h.AddComponent<Image>();
                img.sprite = SpriteFactory.Heart(i < v);
                img.preserveAspect = true;
            }
        }

        private void UpdateTime(int v)
        {
            _timeText.text = v.ToString("D3");
            _timeText.color = v <= 30 ? ColorPalette.AccentRed : Color.white;
        }
    }
}
