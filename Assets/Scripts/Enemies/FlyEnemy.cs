using UnityEngine;
using Unchikun.Core;

namespace Unchikun.Enemies
{
    public class FlyEnemy : EnemyBase
    {
        public float Speed = 1.2f;
        public float Amplitude = 22f / GameConfig.PixelsPerUnit;
        public float AngularFreq = 0.08f * 60f;

        private Vector3 _origin;
        private float _t;
        private int _dir = 1;
        public float PatrolRange = 3f;

        protected override void Awake()
        {
            base.Awake();
            Stompable = false;
            var rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
        }

        private void Start()
        {
            _origin = transform.position;
            Sr.sprite = SpriteFactory.FlyEnemy();
        }

        private void Update()
        {
            _t += Time.deltaTime;
            var pos = transform.position;
            pos.x += _dir * Speed * Time.deltaTime;
            pos.y = _origin.y + Mathf.Sin(_t * AngularFreq) * Amplitude;
            if (pos.x > _origin.x + PatrolRange) _dir = -1;
            if (pos.x < _origin.x - PatrolRange) _dir = 1;
            transform.position = pos;

            if (Sr != null) Sr.flipX = _dir < 0;
        }
    }
}
