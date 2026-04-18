using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class TutorialUI : MonoBehaviour
    {
        private static readonly (string Key, string Title, string Body, string Icon)[] Cards = new[]
        {
            ("← →", "うごく", "うんちくんを左右に動かそう。走るほどスピードが上がるぞ！", "run"),
            ("SPACE / A", "ジャンプ", "ブロックや敵の上を飛び越えよう。長押しで高く跳べるよ。", "jump"),
            ("！", "てきをふむ", "上から踏みつければ倒せる！ただし下から触るとダメージ…", "stomp"),
            ("★", "アイテム", "トイレットペーパー集めてスコアUP。ウォシュレットでシャボン玉シールド！", "item"),
            ("🏁", "ゴール", "ステージの旗までたどりつけばクリア！時間内にゴールへ。", "flag"),
        };

        private void Awake()
        {
            var canvas = UIFactory.CreateCanvas("TutorialCanvas", transform, sortOrder: 5);
            UIFactory.CreateFullScreenPanel(canvas.transform, ColorPalette.Hex("#FFF8E7"));
            var lower = UIFactory.CreateFullScreenPanel(canvas.transform, ColorPalette.Hex("#FFE9BE"));
            lower.anchorMin = new Vector2(0, 0);
            lower.anchorMax = new Vector2(1, 0.5f);

            // Header
            var back = UIFactory.CreateButton(canvas.transform, "← もどる", new Vector2(220, 70),
                new Vector2(0, 1), new Vector2(140, -70), Color.white, ColorPalette.Outline,
                () => SceneRouter.Instance.GoToTitle());
            var backImg = back.GetComponent<Image>();
            if (backImg != null) backImg.color = Color.white;

            var h = UIFactory.CreateText(canvas.transform, "あそびかた", 84, ColorPalette.Hex("#D97938"),
                new Vector2(0.5f, 1f), new Vector2(0, -90), new Vector2(900, 110));
            h.fontStyle = FontStyles.Bold;
            AddShadow(h.gameObject);

            // Cards (3 columns × 2 rows, last row centered)
            for (int i = 0; i < Cards.Length; i++)
            {
                int row = i / 3;
                int col = i % 3;
                float totalInRow = (i >= 3 && Cards.Length - 3 < 3) ? (Cards.Length - 3) : 3;
                float rowWidth = totalInRow * 500 + (totalInRow - 1) * 30;
                float startX = -rowWidth / 2 + 250;
                float x = startX + col * 530;
                float y = 180 - row * 380;
                BuildCard(canvas.transform, new Vector2(x, y), Cards[i]);
            }

            // Start button
            var start = UIFactory.CreateButton(canvas.transform, "ゲームスタート", new Vector2(440, 100),
                new Vector2(0.5f, 0), new Vector2(0, 100), ColorPalette.Hex("#FFD24B"), ColorPalette.Outline,
                () => SceneRouter.Instance.StartGame());
        }

        private void BuildCard(Transform parent, Vector2 pos, (string Key, string Title, string Body, string Icon) card)
        {
            var cardRT = UIFactory.CreatePanel(parent, new Vector2(500, 340), pos,
                new Vector2(0.5f, 0.5f), Color.white);
            AddShadow(cardRT.gameObject, 6);

            // Icon area (placeholder sprite per icon kind)
            var icon = new GameObject("Icon", typeof(RectTransform));
            icon.transform.SetParent(cardRT, false);
            var iconRT = icon.GetComponent<RectTransform>();
            iconRT.anchorMin = iconRT.anchorMax = new Vector2(0.5f, 1f);
            iconRT.pivot = new Vector2(0.5f, 1f);
            iconRT.sizeDelta = new Vector2(140, 140);
            iconRT.anchoredPosition = new Vector2(0, -20);
            var img = icon.AddComponent<Image>();
            img.preserveAspect = true;
            switch (card.Icon)
            {
                case "run":
                case "jump":
                    img.sprite = SpriteFactory.PlayerSprite(card.Icon == "jump" ? 1 : 2);
                    break;
                case "stomp":
                    img.sprite = SpriteFactory.BrushEnemy();
                    break;
                case "item":
                    img.sprite = SpriteFactory.Star();
                    break;
                case "flag":
                    img.sprite = SpriteFactory.Flag();
                    break;
            }

            // Key badge
            var keyRT = UIFactory.CreatePanel(cardRT, new Vector2(160, 34), new Vector2(0, 10),
                new Vector2(0.5f, 0), ColorPalette.Hex("#FFD24B"));
            var keyT = UIFactory.CreateText(keyRT, card.Key, 18, ColorPalette.Outline,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(160, 34));
            keyT.fontStyle = FontStyles.Bold;

            // Title
            var t = UIFactory.CreateText(cardRT, card.Title, 36, ColorPalette.Hex("#D97938"),
                new Vector2(0.5f, 0.35f), Vector2.zero, new Vector2(460, 44));
            t.fontStyle = FontStyles.Bold;

            // Body
            var b = UIFactory.CreateText(cardRT, card.Body, 20, ColorPalette.Outline,
                new Vector2(0.5f, 0.15f), Vector2.zero, new Vector2(460, 80));
            b.fontStyle = FontStyles.Bold;
        }

        private static void AddShadow(GameObject go, float y = 4)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = ColorPalette.Outline;
            sh.effectDistance = new Vector2(0, -y);
        }
    }
}
