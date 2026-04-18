using UnityEngine;
using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Enemies
{
    public abstract class EnemyBase : MonoBehaviour
    {
        public int StompScore = GameConfig.ScoreStomp;
        public bool Stompable = true;
        public float TopTolerance = 0.2f;

        protected SpriteRenderer Sr;
        protected Collider2D Col;

        protected virtual void Awake()
        {
            Sr = GetComponent<SpriteRenderer>() ?? gameObject.AddComponent<SpriteRenderer>();
            Col = GetComponent<Collider2D>();
            if (Col == null)
            {
                var c = gameObject.AddComponent<BoxCollider2D>();
                c.size = Vector2.one * 0.9f;
                Col = c;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision) => HandleContact(collision.collider);
        private void OnCollisionStay2D(Collision2D collision) => HandleContact(collision.collider);
        private void OnTriggerEnter2D(Collider2D other) => HandleContact(other);
        private void OnTriggerStay2D(Collider2D other) => HandleContact(other);

        private void HandleContact(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player == null) return;

            float playerBottom = player.transform.position.y - GameConfig.PlayerHeight * 0.5f;
            float enemyTop = Col.bounds.max.y;

            bool stomp = Stompable && player.Velocity.y < -1.5f && playerBottom >= enemyTop - TopTolerance;
            if (stomp)
            {
                Defeated();
                player.BounceOnStomp();
                GameManager.Instance.AddScore(StompScore);
            }
            else
            {
                player.TakeDamage(transform.position);
            }
        }

        protected virtual void Defeated()
        {
            Destroy(gameObject);
        }
    }
}
