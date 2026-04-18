using UnityEngine;
using UnityEngine.UI;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class TitleUI : MonoBehaviour
    {
        private void Awake()
        {
            var canvas = UIFactory.CreateCanvas("TitleCanvas", transform, sortOrder: 5);

            UIFactory.CreateFullScreenPanel(canvas.transform, new Color(0.56f, 0.86f, 1f, 1f));

            // Background bands (Switch-style)
            var left = UIFactory.CreatePanel(canvas.transform, new Vector2(400, 1080),
                new Vector2(200, 0), new Vector2(0f, 0.5f), ColorPalette.JoyConLeft);
            var right = UIFactory.CreatePanel(canvas.transform, new Vector2(400, 1080),
                new Vector2(-200, 0), new Vector2(1f, 0.5f), ColorPalette.JoyConRight);

            var cardBg = UIFactory.CreatePanel(canvas.transform, new Vector2(1400, 780),
                Vector2.zero, new Vector2(0.5f, 0.5f), new Color(1, 1, 1, 0.95f));

            UIFactory.CreateText(cardBg, "うんちくん\nアドベンチャー", 140, ColorPalette.Outline,
                new Vector2(0.5f, 0.75f), Vector2.zero, new Vector2(1300, 320));

            UIFactory.CreateText(cardBg, "WORLD 1-1 トイレ王国の冒険、はじまり。", 36, ColorPalette.Outline,
                new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(1200, 60));

            UIFactory.CreateButton(cardBg, "スタート", new Vector2(440, 130),
                new Vector2(0.35f, 0.25f), Vector2.zero, ColorPalette.AccentRed, Color.white,
                () => SceneRouter.Instance.StartGame());

            UIFactory.CreateButton(cardBg, "あそびかた", new Vector2(440, 130),
                new Vector2(0.65f, 0.25f), Vector2.zero, ColorPalette.AccentYellow, ColorPalette.Outline,
                () => SceneRouter.Instance.GoToTutorial());

            // Jumping unchi in the middle
            var unchiGO = new GameObject("UnchiTitle");
            unchiGO.transform.SetParent(transform, false);
            unchiGO.transform.position = new Vector3(0, -1f, 0);
            var sr = unchiGO.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.PlayerSprite(1);
            sr.sortingOrder = 5;
            unchiGO.AddComponent<TitleBounce>();

            // Enable mouse/keyboard to also confirm.
            gameObject.AddComponent<TitleKeyboardListener>();
        }
    }

    public class TitleBounce : MonoBehaviour
    {
        private Vector3 _origin;
        private float _t;
        private void Start() { _origin = transform.position; }
        private void Update()
        {
            _t += Time.deltaTime;
            float y = Mathf.Abs(Mathf.Sin(_t * 3f)) * 1.5f;
            transform.position = _origin + new Vector3(0, y, 0);
            transform.localScale = new Vector3(1f, 1f + y * 0.1f, 1f);
        }
    }

    public class TitleKeyboardListener : MonoBehaviour
    {
        private void Update()
        {
            var input = InputReader.Instance;
            if (input != null && input.ConfirmPressed)
            {
                SceneRouter.Instance.StartGame();
            }
        }
    }
}
