using System.Collections;
using UnityEngine;
using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Level
{
    public class QBlock : MonoBehaviour
    {
        public bool Used;
        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _sr.sprite = SpriteFactory.QBlock(false);
        }

        private void OnCollisionEnter2D(Collision2D col)
        {
            if (Used) return;
            var player = col.gameObject.GetComponent<PlayerController>();
            if (player == null) return;
            if (player.Velocity.y <= 0.1f) return;

            float playerTop = player.transform.position.y + GameConfig.PlayerHeight * 0.5f;
            if (playerTop < transform.position.y) Trigger();
        }

        private void Trigger()
        {
            Used = true;
            _sr.sprite = SpriteFactory.QBlock(true);
            StartCoroutine(PopAnimation());

            GameManager.Instance.AddScore(GameConfig.ScoreTP);
            GameManager.Instance.AddTP();
            AudioManager.Instance?.Play(Sfx.Coin);

            var tpGO = new GameObject("TPPop");
            tpGO.transform.position = transform.position + Vector3.up * 0.55f;
            var sr = tpGO.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.TPRoll();
            sr.sortingOrder = 3;
            tpGO.AddComponent<QBlockPoppedCoin>();
        }

        private IEnumerator PopAnimation()
        {
            float t = 0f;
            var origin = transform.position;
            while (t < 0.2f)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin((t / 0.2f) * Mathf.PI) * 0.2f;
                transform.position = origin + new Vector3(0, k, 0);
                yield return null;
            }
            transform.position = origin;
        }
    }

    public class QBlockPoppedCoin : MonoBehaviour
    {
        private float _t;
        private Vector3 _vel = new Vector3(0, 5f, 0);

        private void Update()
        {
            _t += Time.deltaTime;
            transform.position += _vel * Time.deltaTime;
            _vel += Vector3.down * 14f * Time.deltaTime;
            if (_t > 0.45f) Destroy(gameObject);
        }
    }
}
