using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class ResultUI : MonoBehaviour
    {
        public bool IsWin;

        private void Start()
        {
            var canvas = UIFactory.CreateCanvas("ResultCanvas", transform, sortOrder: 5);

            // Dark overlay
            UIFactory.CreateFullScreenPanel(canvas.transform, new Color(0, 0, 0, 0.75f));

            // Card
            var card = UIFactory.CreatePanel(canvas.transform, new Vector2(700, 820),
                Vector2.zero, new Vector2(0.5f, 0.5f), Color.white);
            AddShadow(card.gameObject, 10);

            // Title
            var titleColor = IsWin ? ColorPalette.Hex("#FFD24B") : ColorPalette.Hex("#FF4B4B");
            var title = UIFactory.CreateText(card, IsWin ? "ステージ クリア！" : "ゲームオーバー",
                80, titleColor, new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(680, 100));
            title.fontStyle = FontStyles.Bold;

            // Unchi character
            var charGO = new GameObject("ResultChar", typeof(RectTransform));
            charGO.transform.SetParent(card, false);
            var charRT = charGO.GetComponent<RectTransform>();
            charRT.anchorMin = charRT.anchorMax = new Vector2(0.5f, 1f);
            charRT.pivot = new Vector2(0.5f, 1f);
            charRT.sizeDelta = new Vector2(220, 220);
            charRT.anchoredPosition = new Vector2(0, -180);
            var img = charGO.AddComponent<Image>();
            img.sprite = SpriteFactory.PlayerSprite(IsWin ? 2 : 5);
            img.preserveAspect = true;

            // Stats
            var gm = GameManager.Instance;
            BuildStatRow(card, -420, "スコア", gm.Score.ToString("D6"));
            BuildStatRow(card, -475, "あつめた TP", $"×{gm.TPCount:D2}");
            if (IsWin)
            {
                int elapsed = GameConfig.StartTime - gm.TimeRemaining;
                BuildStatRow(card, -530, "クリアタイム", $"{elapsed}秒");
                int bonus = gm.TimeRemaining * GameConfig.ScoreTimeBonus;
                BuildStatRow(card, -585, "タイムボーナス", $"+{bonus}", bonusColor: true);
            }

            // Buttons
            var retry = UIFactory.CreateButton(card, "", new Vector2(260, 90),
                new Vector2(0.5f, 0), new Vector2(-150, 110), ColorPalette.Hex("#FFD24B"), ColorPalette.Outline,
                () => SceneRouter.Instance.StartGame());
            DecorateBtn(retry, "A", "もういちど");

            var toTitle = UIFactory.CreateButton(card, "", new Vector2(260, 90),
                new Vector2(0.5f, 0), new Vector2(150, 110), ColorPalette.Hex("#6BC8FF"), ColorPalette.Outline,
                () => SceneRouter.Instance.GoToTitle());
            DecorateBtn(toTitle, "B", "タイトルへ");

            // Hint
            var hint = UIFactory.CreateText(card, "Enter = もういちど  ／  Backspace = タイトルへ",
                16, new Color(0.47f, 0.42f, 0.36f), new Vector2(0.5f, 0),
                new Vector2(0, 50), new Vector2(620, 30));
        }

        private void BuildStatRow(Transform parent, float y, string label, string value, bool bonusColor = false)
        {
            var row = UIFactory.CreatePanel(parent, new Vector2(560, 46),
                new Vector2(0, y), new Vector2(0.5f, 1f), new Color(0, 0, 0, 0));
            // Bottom dashed-ish line (Unity UI lacks dash strokes; use thin line)
            var line = UIFactory.CreatePanel(row, new Vector2(560, 2), new Vector2(0, -22),
                new Vector2(0.5f, 0.5f), ColorPalette.Outline);
            var labelColor = bonusColor ? ColorPalette.Hex("#FF4B4B") : ColorPalette.Outline;
            var l = UIFactory.CreateText(row, label, 26, labelColor,
                new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(260, 46), TextAlignmentOptions.Left);
            l.fontStyle = FontStyles.Bold;
            var v = UIFactory.CreateText(row, value, 30, labelColor,
                new Vector2(1f, 0.5f), new Vector2(-40, 0), new Vector2(260, 46), TextAlignmentOptions.Right);
            v.fontStyle = FontStyles.Bold;
        }

        private void DecorateBtn(Button btn, string key, string label)
        {
            var def = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (def != null) Destroy(def.gameObject);
            var keyRT = UIFactory.CreatePanel(btn.transform, new Vector2(44, 44),
                new Vector2(-80, 0), new Vector2(0.5f, 0.5f), Color.white);
            var keyT = UIFactory.CreateText(keyRT, key, 22, ColorPalette.Outline,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44, 44));
            keyT.fontStyle = FontStyles.Bold;
            var labelT = UIFactory.CreateText(btn.transform, label, 26, ColorPalette.Outline,
                new Vector2(0.5f, 0.5f), new Vector2(25, 0), new Vector2(200, 50));
            labelT.fontStyle = FontStyles.Bold;
        }

        private static void AddShadow(GameObject go, float y = 4)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = ColorPalette.Outline;
            sh.effectDistance = new Vector2(0, -y);
        }
    }
}
