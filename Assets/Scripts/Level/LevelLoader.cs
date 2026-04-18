using System.Collections.Generic;
using UnityEngine;
using Unchikun.Core;
using Unchikun.Enemies;
using Unchikun.Items;
using Unchikun.Player;

namespace Unchikun.Level
{
    public class LevelLoader : MonoBehaviour
    {
        public string LevelResource = "Levels/World1-1";

        private Transform _playerTransform;
        private Transform _cameraTransform;
        private int _worldWidth;
        private int _worldHeight;

        private void Start()
        {
            Load();
        }

        private void Load()
        {
            var asset = Resources.Load<TextAsset>(LevelResource);
            if (asset == null)
            {
                Debug.LogError($"Level resource not found: {LevelResource}");
                return;
            }
            var rawLines = asset.text.Replace("\r", string.Empty).Split('\n');
            var lines = new List<string>();
            foreach (var l in rawLines) if (!string.IsNullOrEmpty(l)) lines.Add(l);
            if (lines.Count == 0) return;

            int width = 0;
            foreach (var l in lines) width = Mathf.Max(width, l.Length);
            for (int i = 0; i < lines.Count; i++) lines[i] = lines[i].PadRight(width, '.');

            int height = lines.Count;
            _worldWidth = width;
            _worldHeight = height;

            BuildBackground(width, height);
            BuildForeground(lines, width, height);
            BuildCamera();
        }

        private void BuildBackground(int width, int height)
        {
            // Sky gradient as two stretched quads
            var bgRoot = new GameObject("Background");
            bgRoot.transform.SetParent(transform);

            var sky = new GameObject("SkyTop");
            sky.transform.SetParent(bgRoot.transform);
            sky.transform.position = new Vector3(width * 0.5f, height * 0.75f, 10f);
            var sr = sky.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Solid(4, 4, ColorPalette.SkyTop);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, height * 0.5f);
            sr.sortingOrder = -30;

            var sky2 = new GameObject("SkyBottom");
            sky2.transform.SetParent(bgRoot.transform);
            sky2.transform.position = new Vector3(width * 0.5f, height * 0.25f, 10f);
            var sr2 = sky2.AddComponent<SpriteRenderer>();
            sr2.sprite = SpriteFactory.Solid(4, 4, ColorPalette.SkyBottom);
            sr2.drawMode = SpriteDrawMode.Tiled;
            sr2.size = new Vector2(width, height * 0.5f);
            sr2.sortingOrder = -29;

            // Sun
            var sun = new GameObject("Sun");
            sun.transform.SetParent(bgRoot.transform);
            sun.transform.position = new Vector3(4f, height - 2.5f, 5f);
            var sunSr = sun.AddComponent<SpriteRenderer>();
            sunSr.sprite = SpriteFactory.Sun();
            sunSr.sortingOrder = -25;
            sun.AddComponent<SpinRotation>().speed = 12f;
        }

        private void BuildForeground(List<string> lines, int width, int height)
        {
            var terrainParent = new GameObject("Terrain");
            terrainParent.transform.SetParent(transform);
            var enemyParent = new GameObject("Enemies");
            enemyParent.transform.SetParent(transform);
            var itemParent = new GameObject("Items");
            itemParent.transform.SetParent(transform);
            var decorParent = new GameObject("Decor");
            decorParent.transform.SetParent(transform);

            for (int row = 0; row < lines.Count; row++)
            {
                for (int col = 0; col < width; col++)
                {
                    char c = lines[row][col];
                    float x = col + 0.5f;
                    float y = (height - 1 - row) + 0.5f;

                    switch (c)
                    {
                        case '#': SpawnGround(terrainParent.transform, x, y); break;
                        case 'B': SpawnBrick(terrainParent.transform, x, y); break;
                        case '?': SpawnQBlock(terrainParent.transform, x, y); break;
                        case '|': SpawnPipeTop(terrainParent.transform, x, y); break;
                        case 'I': SpawnPipeBody(terrainParent.transform, x, y); break;
                        case 'C': SpawnTPRoll(itemParent.transform, x, y); break;
                        case 'S': SpawnStar(itemParent.transform, x, y); break;
                        case 'W': SpawnWashlet(itemParent.transform, x, y); break;
                        case 'F': SpawnFly(enemyParent.transform, x, y); break;
                        case 'X': SpawnBrush(enemyParent.transform, x, y); break;
                        case 'G': SpawnGoal(terrainParent.transform, x, y); break;
                        case 'P': SpawnPlayer(x, y); break;
                        case 'H': SpawnHill(decorParent.transform, x, y); break;
                        case 'c': SpawnCloud(decorParent.transform, x, y); break;
                    }
                }
            }
        }

        private void SpawnGround(Transform p, float x, float y)
        {
            var go = CreateTile("Ground", p, x, y, SpriteFactory.Ground(), addCollider: true, isPlatform: true);
            go.tag = "Ground";
        }

        private void SpawnBrick(Transform p, float x, float y)
        {
            CreateTile("Brick", p, x, y, SpriteFactory.Brick(), addCollider: true, isPlatform: true);
        }

        private void SpawnQBlock(Transform p, float x, float y)
        {
            var go = CreateTile("QBlock", p, x, y, SpriteFactory.QBlock(false), addCollider: true, isPlatform: true);
            go.AddComponent<QBlock>();
        }

        private void SpawnPipeTop(Transform p, float x, float y)
        {
            var go = new GameObject("PipeTop");
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x + 0.5f, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.PipeTop();
            sr.sortingOrder = 1;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2f, 1f);
        }

        private void SpawnPipeBody(Transform p, float x, float y)
        {
            var go = new GameObject("PipeBody");
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x + 0.25f, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.PipeBody();
            sr.sortingOrder = 1;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.5f, 1f);
        }

        private void SpawnTPRoll(Transform p, float x, float y) => CreateItem("TPRoll", p, x, y).AddComponent<TPRollPickup>();
        private void SpawnStar(Transform p, float x, float y) => CreateItem("Star", p, x, y).AddComponent<StarPickup>();
        private void SpawnWashlet(Transform p, float x, float y) => CreateItem("Washlet", p, x, y).AddComponent<WashletPickup>();

        private void SpawnFly(Transform p, float x, float y)
        {
            var go = CreateActor("Fly", p, x, y);
            go.AddComponent<FlyEnemy>();
        }

        private void SpawnBrush(Transform p, float x, float y)
        {
            var go = CreateActor("Brush", p, x, y);
            go.AddComponent<BrushEnemy>();
        }

        private void SpawnGoal(Transform p, float x, float y)
        {
            var go = new GameObject("Goal");
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x, y + 1f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Flag();
            sr.sortingOrder = 1;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.5f, 3f);
            go.AddComponent<Goal>();
        }

        private void SpawnPlayer(float x, float y)
        {
            var go = new GameObject("Player");
            go.transform.position = new Vector3(x, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = GameConfig.GravityScale;
            rb.freezeRotation = true;
            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(GameConfig.PlayerWidth, GameConfig.PlayerHeight);
            col.direction = CapsuleDirection2D.Vertical;
            go.AddComponent<PlayerAnimator>();
            var ctrl = go.AddComponent<PlayerController>();
            ctrl.RespawnPoint = new Vector2(x, y);
            _playerTransform = go.transform;
        }

        private void SpawnHill(Transform p, float x, float y)
        {
            var go = new GameObject("Hill");
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x, y - 0.3f, 4f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Hill();
            sr.sortingOrder = -10;
        }

        private void SpawnCloud(Transform p, float x, float y)
        {
            var go = new GameObject("Cloud");
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x, y, 5f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Cloud();
            sr.sortingOrder = -20;
            var drift = go.AddComponent<CloudDrift>();
            drift.Speed = Random.Range(0.3f, 0.7f);
            drift.Bounds = new Vector2(0f, _worldWidth);
        }

        private GameObject CreateTile(string name, Transform p, float x, float y, Sprite sprite,
            bool addCollider, bool isPlatform)
        {
            var go = new GameObject(name);
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1;
            if (addCollider) go.AddComponent<BoxCollider2D>();
            return go;
        }

        private GameObject CreateItem(string name, Transform p, float x, float y)
        {
            var go = new GameObject(name);
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.AddComponent<SpriteRenderer>().sortingOrder = 3;
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;
            col.isTrigger = true;
            return go;
        }

        private GameObject CreateActor(string name, Transform p, float x, float y)
        {
            var go = new GameObject(name);
            go.transform.SetParent(p, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.AddComponent<SpriteRenderer>().sortingOrder = 4;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.85f, 0.85f);
            return go;
        }

        private void BuildCamera()
        {
            var camGO = GameObject.Find("Main Camera");
            if (camGO == null)
            {
                camGO = new GameObject("Main Camera");
                var cam = camGO.AddComponent<Camera>();
                cam.orthographic = true;
                cam.tag = "MainCamera";
                camGO.AddComponent<AudioListener>();
            }
            var camera = camGO.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = _worldHeight * 0.5f;
            camera.backgroundColor = ColorPalette.SkyBottom;

            float viewHalfW = camera.orthographicSize * ((float)GameConfig.LogicalWidth / GameConfig.LogicalHeight);

            camGO.transform.position = new Vector3(_worldHeight * 0.5f, _worldHeight * 0.5f, -10f);

            var follow = camGO.GetComponent<CameraFollow>();
            if (follow == null) follow = camGO.AddComponent<CameraFollow>();
            follow.Target = _playerTransform;
            follow.MinX = viewHalfW;
            follow.MaxX = Mathf.Max(viewHalfW, _worldWidth - viewHalfW);
            follow.FixedY = _worldHeight * 0.5f;
            follow.LeftOffset = camera.orthographicSize * (2f * GameConfig.CameraLeftOffsetRatio) * ((float)GameConfig.LogicalWidth / GameConfig.LogicalHeight);
            follow.Lerp = GameConfig.CameraFollowLerp;
        }
    }

    public class SpinRotation : MonoBehaviour
    {
        public float speed = 10f;
        private void Update() => transform.Rotate(0, 0, speed * Time.deltaTime);
    }

    public class CloudDrift : MonoBehaviour
    {
        public float Speed = 0.5f;
        public Vector2 Bounds;

        private void Update()
        {
            var p = transform.position;
            p.x -= Speed * Time.deltaTime;
            if (p.x < Bounds.x - 4f) p.x = Bounds.y + 4f;
            transform.position = p;
        }
    }

    public class CameraFollow : MonoBehaviour
    {
        public Transform Target;
        public float MinX;
        public float MaxX;
        public float FixedY;
        public float LeftOffset;
        public float Lerp = 0.14f;

        private void LateUpdate()
        {
            if (Target == null) return;
            float tx = Target.position.x + LeftOffset;
            float nx = Mathf.Lerp(transform.position.x, tx, Lerp);
            nx = Mathf.Clamp(nx, MinX, MaxX);
            transform.position = new Vector3(nx, FixedY, transform.position.z);
        }
    }
}
