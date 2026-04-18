using UnityEngine;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class TutorialUI : MonoBehaviour
    {
        private static readonly (string Title, string Body)[] Cards = new[]
        {
            ("⬅ ➡ で移動", "矢印キーや A / D で左右に歩きます。"),
            ("スペースでジャンプ", "Space / ↑ / W / Z のいずれかでジャンプ。押しっぱなしで高く飛びます。"),
            ("敵を踏みつけろ", "ブラシは頭の上から踏むとやっつけられます。ハエには触らないで！"),
            ("アイテムを集めよう", "TPロール=+100 / ウォシュレット=シールド5秒 / スター=+1000＆シールド7秒"),
            ("ゴールの旗を目指せ", "時間内にゴールに到達すれば、残り時間×10点のボーナス！"),
        };

        private void Awake()
        {
            var canvas = UIFactory.CreateCanvas("TutorialCanvas", transform, sortOrder: 5);

            UIFactory.CreatePanel(canvas.transform, new Vector2(1920, 1080), Vector2.zero,
                new Vector2(0.5f, 0.5f), new Color(0.53f, 0.86f, 1f, 1f));

            UIFactory.CreateText(canvas.transform, "あそびかた", 110, ColorPalette.Outline,
                new Vector2(0.5f, 1f), new Vector2(0, -140), new Vector2(1200, 150));

            for (int i = 0; i < Cards.Length; i++)
            {
                float row = i / 3;
                float col = i % 3;
                float x = -640 + col * 640;
                float y = 100 - row * 320;

                var card = UIFactory.CreatePanel(canvas.transform, new Vector2(560, 280),
                    new Vector2(x, y), new Vector2(0.5f, 0.5f), new Color(1, 1, 1, 0.95f));
                UIFactory.CreateText(card, Cards[i].Title, 42, ColorPalette.AccentRed,
                    new Vector2(0.5f, 0.8f), Vector2.zero, new Vector2(520, 70));
                UIFactory.CreateText(card, Cards[i].Body, 28, ColorPalette.Outline,
                    new Vector2(0.5f, 0.35f), Vector2.zero, new Vector2(510, 140));
            }

            UIFactory.CreateButton(canvas.transform, "ゲームスタート", new Vector2(520, 140),
                new Vector2(0.5f, 0f), new Vector2(0, 130), ColorPalette.AccentRed, Color.white,
                () => SceneRouter.Instance.StartGame());

            UIFactory.CreateButton(canvas.transform, "もどる", new Vector2(260, 110),
                new Vector2(0f, 0f), new Vector2(180, 120), new Color(0, 0, 0, 0.2f), Color.white,
                () => SceneRouter.Instance.GoToTitle());
        }
    }
}
