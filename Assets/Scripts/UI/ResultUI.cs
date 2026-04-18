using UnityEngine;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class ResultUI : MonoBehaviour
    {
        public bool IsWin;

        private void Start()
        {
            var canvas = UIFactory.CreateCanvas("ResultCanvas", transform, sortOrder: 5);

            var bg = IsWin ? new Color(1f, 0.94f, 0.6f, 1f) : new Color(0.25f, 0.25f, 0.3f, 1f);
            UIFactory.CreatePanel(canvas.transform, new Vector2(1920, 1080), Vector2.zero,
                new Vector2(0.5f, 0.5f), bg);

            string title = IsWin ? "ステージ クリア！" : "ゲームオーバー";
            Color titleColor = IsWin ? ColorPalette.AccentRed : ColorPalette.AccentYellow;
            UIFactory.CreateText(canvas.transform, title, 140, titleColor,
                new Vector2(0.5f, 1f), new Vector2(0, -200), new Vector2(1600, 180));

            var gm = GameManager.Instance;
            UIFactory.CreateText(canvas.transform,
                $"SCORE {gm.Score:D6}\nTP ×{gm.TPCount:D2}\nTIME {gm.TimeRemaining:D3}\nBONUS {(gm.TimeRemaining * GameConfig.ScoreTimeBonus):D4}",
                48, IsWin ? ColorPalette.Outline : Color.white,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200, 420));

            UIFactory.CreateButton(canvas.transform, "もういちど", new Vector2(440, 130),
                new Vector2(0.35f, 0.2f), Vector2.zero, ColorPalette.AccentRed, Color.white,
                () => SceneRouter.Instance.StartGame());

            UIFactory.CreateButton(canvas.transform, "タイトルへ", new Vector2(440, 130),
                new Vector2(0.65f, 0.2f), Vector2.zero, ColorPalette.AccentYellow, ColorPalette.Outline,
                () => SceneRouter.Instance.GoToTitle());

            // mascot (win=05 excited / lose=04 sleep)
            var go = new GameObject("Mascot");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(-5f, -1f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.PlayerSprite(IsWin ? 1 : 4);
            sr.sortingOrder = 5;
            go.transform.localScale = Vector3.one * 3f;
        }
    }
}
