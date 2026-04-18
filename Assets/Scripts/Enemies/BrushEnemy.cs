using UnityEngine;
using Unchikun.Core;

namespace Unchikun.Enemies
{
    public class BrushEnemy : EnemyBase
    {
        public float Speed = 1.3f;
        public float PatrolRange = 2f;

        private Rigidbody2D _rb;
        private Vector3 _origin;
        private int _dir = 1;

        protected override void Awake()
        {
            base.Awake();
            Stompable = true;
            _rb = GetComponent<Rigidbody2D>();
            if (_rb == null)
            {
                _rb = gameObject.AddComponent<Rigidbody2D>();
                _rb.gravityScale = GameConfig.GravityScale;
                _rb.freezeRotation = true;
            }
        }

        private void Start()
        {
            _origin = transform.position;
            Sr.sprite = SpriteFactory.BrushEnemy();
        }

        private void FixedUpdate()
        {
            var v = _rb.linearVelocity;
            v.x = _dir * Speed;
            _rb.linearVelocity = v;

            var pos = transform.position;
            if (pos.x > _origin.x + PatrolRange) _dir = -1;
            if (pos.x < _origin.x - PatrolRange) _dir = 1;
            Sr.flipX = _dir < 0;
        }
    }
}
