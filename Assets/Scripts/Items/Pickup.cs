using UnityEngine;
using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Items
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public abstract class Pickup : MonoBehaviour
    {
        public int Score = GameConfig.ScoreTP;
        public float BobAmplitude = 4f / GameConfig.PixelsPerUnit;
        public float BobFrequency = 0.08f * 60f;

        private Vector3 _origin;
        private float _t;

        protected virtual void Start()
        {
            _origin = transform.position;
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        private void Update()
        {
            _t += Time.deltaTime;
            var pos = _origin;
            pos.y += Mathf.Sin(_t * BobFrequency) * BobAmplitude;
            transform.position = pos;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player == null) return;
            OnCollect(player);
            GameManager.Instance.AddScore(Score);
            SpawnPopText("+" + Score);
            Destroy(gameObject);
        }

        protected abstract void OnCollect(PlayerController player);

        protected void SpawnPopText(string text)
        {
            var go = new GameObject("Pop");
            go.transform.position = transform.position + Vector3.up * 0.4f;
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 28;
            tm.color = ColorPalette.AccentYellow;
            tm.anchor = TextAnchor.MiddleCenter;
            go.AddComponent<FloatingText>();
        }
    }

    public class FloatingText : MonoBehaviour
    {
        private TextMesh _tm;
        private float _life = 0.7f;
        private float _t;
        private void Awake() { _tm = GetComponent<TextMesh>(); }
        private void Update()
        {
            _t += Time.deltaTime;
            transform.position += Vector3.up * Time.deltaTime * 1.2f;
            float a = Mathf.Clamp01(1f - _t / _life);
            if (_tm != null)
            {
                var c = _tm.color; c.a = a; _tm.color = c;
            }
            if (_t >= _life) Destroy(gameObject);
        }
    }
}
