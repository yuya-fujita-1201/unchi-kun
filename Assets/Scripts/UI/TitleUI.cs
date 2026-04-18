using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unchikun.Core;

namespace Unchikun.UI
{
    public class TitleUI : MonoBehaviour
    {
        private void Awake()
        {
            var canvas = UIFactory.CreateCanvas("TitleCanvas", transform, sortOrder: 5);

            BuildSky(canvas.transform);
            BuildGround(canvas.transform);
            BuildSun(canvas.transform);
            BuildClouds(canvas.transform);
            BuildTitleContent(canvas.transform);
            BuildJoyCons(canvas.transform);

            gameObject.AddComponent<TitleKeyboardListener>();
        }

        // ------- layers -------

        private void BuildSky(Transform parent)
        {
            var topBand = UIFactory.CreateFullScreenPanel(parent, ColorPalette.Hex("#8FDCFF"));
            topBand.name = "SkyTop";
            topBand.anchorMin = new Vector2(0, 0.55f);
            topBand.anchorMax = new Vector2(1, 1);
            topBand.offsetMin = Vector2.zero;
            topBand.offsetMax = Vector2.zero;

            var midBand = UIFactory.CreateFullScreenPanel(parent, ColorPalette.Hex("#BEE9FF"));
            midBand.name = "SkyMid";
            midBand.anchorMin = new Vector2(0, 0.32f);
            midBand.anchorMax = new Vector2(1, 0.55f);
            midBand.offsetMin = Vector2.zero;
            midBand.offsetMax = Vector2.zero;

            var bottomBand = UIFactory.CreateFullScreenPanel(parent, ColorPalette.Hex("#E9F7D6"));
            bottomBand.name = "SkyBottom";
            bottomBand.anchorMin = new Vector2(0, 0.32f);
            bottomBand.anchorMax = new Vector2(1, 0.42f);
            bottomBand.offsetMin = Vector2.zero;
            bottomBand.offsetMax = Vector2.zero;
        }

        private void BuildGround(Transform parent)
        {
            // hills band
            var hillsBand = UIFactory.CreateFullScreenPanel(parent, new Color(0, 0, 0, 0));
            hillsBand.name = "HillsBand";
            hillsBand.anchorMin = new Vector2(0, 0);
            hillsBand.anchorMax = new Vector2(1, 0.40f);
            hillsBand.offsetMin = Vector2.zero;
            hillsBand.offsetMax = Vector2.zero;
            CreateSpriteImage(hillsBand, "Hill-L", "Art/Hill",
                new Vector2(0.2f, 0.2f), new Vector2(0, 0), new Vector2(720, 310), ColorPalette.Hex("#7ED957"));
            CreateSpriteImage(hillsBand, "Hill-C", "Art/Hill",
                new Vector2(0.55f, 0.15f), new Vector2(0, 0), new Vector2(900, 360), ColorPalette.Hex("#5AB544"));
            CreateSpriteImage(hillsBand, "Hill-R", "Art/Hill",
                new Vector2(0.88f, 0.22f), new Vector2(0, 0), new Vector2(640, 280), ColorPalette.Hex("#7ED957"));

            // grass front strip (darker bottom + lighter top + outline)
            var grassOutline = UIFactory.CreateFullScreenPanel(parent, ColorPalette.Outline);
            grassOutline.name = "GrassOutline";
            grassOutline.anchorMin = new Vector2(0, 0.30f);
            grassOutline.anchorMax = new Vector2(1, 0.306f);

            var grassLight = UIFactory.CreateFullScreenPanel(parent, ColorPalette.Hex("#7ED957"));
            grassLight.name = "GrassLight";
            grassLight.anchorMin = new Vector2(0, 0.06f);
            grassLight.anchorMax = new Vector2(1, 0.30f);

            var grassDark = UIFactory.CreateFullScreenPanel(parent, ColorPalette.Hex("#5AB544"));
            grassDark.name = "GrassDark";
            grassDark.anchorMin = new Vector2(0, 0);
            grassDark.anchorMax = new Vector2(1, 0.07f);
        }

        private void BuildSun(Transform parent)
        {
            var sun = CreateSpriteImage(parent, "Sun", "Art/Sun",
                new Vector2(1f, 1f), new Vector2(-180, -180), new Vector2(260, 260), Color.white);
            sun.gameObject.AddComponent<UIRotator>().speedDeg = 18f;
        }

        private void BuildClouds(Transform parent)
        {
            var cloudLayer = UIFactory.CreateFullScreenPanel(parent, new Color(0, 0, 0, 0));
            cloudLayer.name = "Clouds";
            for (int i = 0; i < 6; i++)
            {
                float scale = 0.6f + (i % 3) * 0.25f;
                float y = 0.55f + (i * 0.08f) % 0.4f;
                var c = CreateSpriteImage(cloudLayer, $"Cloud{i}", "Art/Cloud",
                    new Vector2(0, y), new Vector2(Random.Range(100f, 1800f), 0),
                    new Vector2(260 * scale, 120 * scale), Color.white);
                var drift = c.gameObject.AddComponent<UICloudDrift>();
                drift.speed = 20f + i * 6f;
            }
        }

        private void BuildTitleContent(Transform parent)
        {
            // Badge
            var badgeRT = UIFactory.CreatePanel(parent, new Vector2(420, 46),
                new Vector2(0, -140), new Vector2(0.5f, 1f), ColorPalette.Hex("#FF4B4B"));
            AddOutline(badgeRT.gameObject, ColorPalette.Outline, new Vector2(0, -4));
            AddPill(badgeRT, 999);
            badgeRT.localRotation = Quaternion.Euler(0, 0, -3f);
            var badgeText = UIFactory.CreateText(badgeRT, "Nintendo Switch™ 風 プロトタイプ", 22, Color.white,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 46));
            badgeText.fontStyle = FontStyles.Bold;

            // Main logo
            var logoJp = UIFactory.CreateText(parent, "うんちくん", 160, ColorPalette.Hex("#FFD24B"),
                new Vector2(0.5f, 1f), new Vector2(0, -300), new Vector2(1400, 180));
            logoJp.fontStyle = FontStyles.Bold;
            AddOutline(logoJp.gameObject, ColorPalette.Outline, new Vector2(0, -8));
            AddTextOutline(logoJp);

            var logoEn = UIFactory.CreateText(parent, "アドベンチャー", 100, ColorPalette.Hex("#6BC8FF"),
                new Vector2(0.5f, 1f), new Vector2(0, -430), new Vector2(1400, 130));
            logoEn.fontStyle = FontStyles.Bold;
            AddOutline(logoEn.gameObject, ColorPalette.Outline, new Vector2(0, -8));
            AddTextOutline(logoEn);

            // Subtitle
            var subRT = UIFactory.CreatePanel(parent, new Vector2(520, 52),
                new Vector2(0, -520), new Vector2(0.5f, 1f), ColorPalette.Hex("#FFF3C6"));
            AddOutline(subRT.gameObject, ColorPalette.Outline, new Vector2(0, -4));
            AddPill(subRT, 999);
            var subText = UIFactory.CreateText(subRT, "〜 トイレ王国の大冒険 〜", 28, ColorPalette.Outline,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 52));
            subText.fontStyle = FontStyles.Bold;

            // Character (Unchi-kun)
            var charGO = new GameObject("TitleChar", typeof(RectTransform));
            charGO.transform.SetParent(parent, false);
            var charRT = charGO.GetComponent<RectTransform>();
            charRT.anchorMin = charRT.anchorMax = new Vector2(0.5f, 0.4f);
            charRT.pivot = new Vector2(0.5f, 0.5f);
            charRT.sizeDelta = new Vector2(260, 260);
            charRT.anchoredPosition = Vector2.zero;
            var charImg = charGO.AddComponent<Image>();
            charImg.sprite = SpriteFactory.PlayerSprite(2);
            charImg.preserveAspect = true;
            AddOutline(charGO, new Color(0, 0, 0, 0.3f), new Vector2(0, -10));
            charGO.AddComponent<UIBobAnimation>();

            // Action buttons
            var btnA = UIFactory.CreateButton(parent, "", new Vector2(260, 90),
                new Vector2(0.5f, 0), new Vector2(-150, 170), ColorPalette.Hex("#FFD24B"), ColorPalette.Outline,
                () => SceneRouter.Instance.StartGame());
            DecorateTitleButton(btnA, "A", "スタート");

            var btnY = UIFactory.CreateButton(parent, "", new Vector2(260, 90),
                new Vector2(0.5f, 0), new Vector2(150, 170), ColorPalette.Hex("#6BC8FF"), ColorPalette.Outline,
                () => SceneRouter.Instance.GoToTutorial());
            DecorateTitleButton(btnY, "Y", "あそびかた");

            // Press hint
            var hint = UIFactory.CreateText(parent, "← → または A/D で移動   ／   スペース・↑・W でジャンプ",
                18, ColorPalette.Outline, new Vector2(0.5f, 0), new Vector2(0, 80),
                new Vector2(1200, 40));
            hint.fontStyle = FontStyles.Bold;
        }

        private void BuildJoyCons(Transform parent)
        {
            BuildJoyCon(parent, left: true);
            BuildJoyCon(parent, left: false);
        }

        private void BuildJoyCon(Transform parent, bool left)
        {
            var body = UIFactory.CreatePanel(parent, new Vector2(130, 260),
                new Vector2(left ? 80 : -80, 80), new Vector2(left ? 0 : 1, 0),
                left ? ColorPalette.Hex("#00C3E3") : ColorPalette.Hex("#FF3C5C"));
            AddRoundCorners(body, 30);
            AddOutline(body.gameObject, ColorPalette.Outline, new Vector2(0, -6));

            // Stick
            var stick = UIFactory.CreatePanel(body, new Vector2(46, 46),
                new Vector2(0, left ? 80 : -60), new Vector2(0.5f, 0.5f),
                ColorPalette.Hex("#1D1D25"));
            AddRoundCorners(stick, 23);
            AddOutline(stick.gameObject, ColorPalette.Outline, new Vector2(0, -3));

            if (left)
            {
                // D-pad (2x2)
                for (int i = 0; i < 4; i++)
                {
                    float x = (i % 2 == 0 ? -15 : 15);
                    float y = (i < 2 ? 15 : -15);
                    var d = UIFactory.CreatePanel(body, new Vector2(22, 22),
                        new Vector2(x, -70 + y), new Vector2(0.5f, 0.5f),
                        ColorPalette.Hex("#1D1D25"));
                    AddRoundCorners(d, 4);
                }
            }
            else
            {
                // ABXY
                CreateFaceButton(body, "X", new Vector2(0, 80), Color.white);
                CreateFaceButton(body, "Y", new Vector2(-25, 55), Color.white);
                CreateFaceButton(body, "A", new Vector2(25, 55), Color.white);
                CreateFaceButton(body, "B", new Vector2(0, 30), Color.white);
            }
        }

        private void CreateFaceButton(Transform parent, string label, Vector2 pos, Color labelColor)
        {
            var p = UIFactory.CreatePanel(parent, new Vector2(28, 28), pos, new Vector2(0.5f, 0.5f),
                ColorPalette.Hex("#1D1D25"));
            AddRoundCorners(p, 14);
            AddOutline(p.gameObject, ColorPalette.Outline, new Vector2(0, -2));
            var t = UIFactory.CreateText(p, label, 16, labelColor,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(28, 28));
            t.fontStyle = FontStyles.Bold;
        }

        private void DecorateTitleButton(Button btn, string key, string label)
        {
            // Remove default label created by UIFactory
            var defaultLabel = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (defaultLabel != null) Destroy(defaultLabel.gameObject);

            // Key badge (circle)
            var keyRT = UIFactory.CreatePanel(btn.transform, new Vector2(50, 50),
                new Vector2(-85, 0), new Vector2(0.5f, 0.5f), Color.white);
            AddRoundCorners(keyRT, 25);
            AddOutline(keyRT.gameObject, ColorPalette.Outline, new Vector2(0, -2));
            var keyT = UIFactory.CreateText(keyRT, key, 26, ColorPalette.Outline,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(50, 50));
            keyT.fontStyle = FontStyles.Bold;

            // Label text
            var labelT = UIFactory.CreateText(btn.transform, label, 32, ColorPalette.Outline,
                new Vector2(0.5f, 0.5f), new Vector2(30, 0), new Vector2(220, 60));
            labelT.fontStyle = FontStyles.Bold;

            AddRoundCorners(btn.GetComponent<RectTransform>(), 20);
        }

        // ------- helpers -------

        private static Image CreateSpriteImage(Transform parent, string name, string resourcePath,
            Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color tint)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;
            var img = go.AddComponent<Image>();
            img.sprite = Resources.Load<Sprite>(resourcePath);
            img.color = tint;
            img.preserveAspect = true;
            return img;
        }

        private static void AddOutline(GameObject go, Color color, Vector2 distance)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = color;
            sh.effectDistance = distance;
        }

        private static void AddTextOutline(TextMeshProUGUI tmp)
        {
            if (tmp.fontSharedMaterial == null) return;
            tmp.outlineColor = ColorPalette.Outline;
            tmp.outlineWidth = 0.3f;
        }

        private static void AddRoundCorners(RectTransform rt, float radius)
        {
            // UGUI doesn't support rounded corners on plain Image without masks/sprites.
            // Placeholder — using an Image mask sprite would be ideal; we leave visual
            // as sharp corners for now but tag radius for future enhancement.
        }

        private static void AddPill(RectTransform rt, float radius)
        {
            // Placeholder; see AddRoundCorners.
        }
    }

    public class UIRotator : MonoBehaviour
    {
        public float speedDeg = 30f;
        private RectTransform _rt;
        private void Awake() { _rt = GetComponent<RectTransform>(); }
        private void Update()
        {
            if (_rt == null) return;
            _rt.Rotate(0, 0, speedDeg * Time.deltaTime);
        }
    }

    public class UICloudDrift : MonoBehaviour
    {
        public float speed = 30f;
        private RectTransform _rt;
        private void Awake() { _rt = GetComponent<RectTransform>(); }
        private void Update()
        {
            if (_rt == null) return;
            var p = _rt.anchoredPosition;
            p.x -= speed * Time.deltaTime;
            var parent = _rt.parent as RectTransform;
            float parentW = parent != null ? parent.rect.width : 1920f;
            if (p.x < -200) p.x = parentW + 200;
            _rt.anchoredPosition = p;
        }
    }

    public class UIBobAnimation : MonoBehaviour
    {
        public float amplitude = 12f;
        public float frequency = 2.5f;
        private RectTransform _rt;
        private Vector2 _origin;
        private float _t;
        private void Awake() { _rt = GetComponent<RectTransform>(); _origin = _rt.anchoredPosition; }
        private void Update()
        {
            _t += Time.deltaTime;
            var p = _origin;
            p.y += Mathf.Sin(_t * frequency) * amplitude;
            _rt.anchoredPosition = p;
            _rt.localScale = new Vector3(1f, 1f + Mathf.Sin(_t * frequency) * 0.03f, 1f);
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
