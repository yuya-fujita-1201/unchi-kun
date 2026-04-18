using System.Collections.Generic;
using UnityEngine;
using Unchikun.Core;
using Unchikun.Enemies;

namespace Unchikun.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        public Vector2 RespawnPoint;
        public bool IsGrounded { get; private set; }
        public int Facing { get; private set; } = 1;
        public bool IsHurt { get; private set; }

        private Rigidbody2D _rb;
        private CapsuleCollider2D _col;
        private PlayerAnimator _anim;
        private float _coyote;
        private float _jumpBuffer;
        private float _invincibility;
        private bool _lastJumpHeld;
        private Vector2 _prevVelocity;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<CapsuleCollider2D>();
            _anim = GetComponent<PlayerAnimator>();

            _rb.gravityScale = GameConfig.GravityScale;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _col.size = new Vector2(GameConfig.PlayerWidth, GameConfig.PlayerHeight);
            _col.direction = CapsuleDirection2D.Vertical;
        }

        private void Start()
        {
            RespawnPoint = transform.position;
        }

        private void Update()
        {
            if (_invincibility > 0f) _invincibility -= Time.deltaTime;
            _anim?.Tick(_rb.linearVelocity, IsGrounded, Facing, _invincibility > 0f,
                GameManager.Instance != null && GameManager.Instance.ShieldRemaining > 0f);

            if (transform.position.y < -6f)
            {
                Respawn(true);
            }
        }

        private void FixedUpdate()
        {
            var input = InputReader.Instance;
            if (input == null) return;

            float h = input.Horizontal;
            var v = _rb.linearVelocity;

            if (Mathf.Abs(h) > 0.01f)
            {
                v.x += h * GameConfig.MoveAccel * Time.fixedDeltaTime;
                Facing = h > 0 ? 1 : -1;
            }
            else
            {
                v.x *= Mathf.Pow(GameConfig.Friction, 60f * Time.fixedDeltaTime);
                if (Mathf.Abs(v.x) < 0.05f) v.x = 0f;
            }
            v.x = Mathf.Clamp(v.x, -GameConfig.MoveMax, GameConfig.MoveMax);

            IsGrounded = CheckGrounded();
            if (IsGrounded) _coyote = GameConfig.CoyoteTime;
            else _coyote = Mathf.Max(0f, _coyote - Time.fixedDeltaTime);

            if (input.JumpPressed) _jumpBuffer = GameConfig.JumpBuffer;
            else _jumpBuffer = Mathf.Max(0f, _jumpBuffer - Time.fixedDeltaTime);

            if (_jumpBuffer > 0f && _coyote > 0f)
            {
                v.y = GameConfig.JumpV;
                _jumpBuffer = 0f;
                _coyote = 0f;
                AudioManager.Instance?.Play(Sfx.Jump);
            }

            if (!input.JumpHeld && v.y > GameConfig.VariableJumpCap)
            {
                v.y = GameConfig.VariableJumpCap;
            }

            v.y = Mathf.Max(v.y, -GameConfig.MaxFall);

            _rb.linearVelocity = v;
            _prevVelocity = v;
        }

        private static readonly List<Collider2D> _groundBuf = new List<Collider2D>(8);

        private bool CheckGrounded()
        {
            var origin = (Vector2)transform.position +
                Vector2.down * (GameConfig.PlayerHeight * 0.5f + 0.03f);
            float radius = GameConfig.PlayerWidth * 0.45f;
            _groundBuf.Clear();
            var filter = new ContactFilter2D { useTriggers = false };
            Physics2D.OverlapCircle(origin, radius, filter, _groundBuf);
            foreach (var c in _groundBuf)
            {
                if (c == null || c.gameObject == gameObject) continue;
                if (c.GetComponent<EnemyBase>() != null) continue;
                return true;
            }
            return false;
        }

        public void BounceOnStomp()
        {
            var v = _rb.linearVelocity;
            v.y = GameConfig.JumpVSmall;
            _rb.linearVelocity = v;
            AudioManager.Instance?.Play(Sfx.Stomp);
        }

        public bool TakeDamage(Vector2 sourcePos)
        {
            if (_invincibility > 0f) return false;
            bool damaged = GameManager.Instance.ApplyDamage();
            if (damaged)
            {
                AudioManager.Instance?.Play(Sfx.Damage);
                float dir = Mathf.Sign(transform.position.x - sourcePos.x);
                if (Mathf.Approximately(dir, 0f)) dir = -Facing;
                _rb.linearVelocity = new Vector2(dir * 6f, GameConfig.JumpVSmall);
                IsHurt = true;
                _invincibility = GameConfig.InvincibleDuration;
                Invoke(nameof(ClearHurt), 0.5f);
            }
            else
            {
                AudioManager.Instance?.Play(Sfx.ShieldBreak);
                _invincibility = 1f;
            }
            return damaged;
        }

        private void ClearHurt() => IsHurt = false;

        public void Respawn(bool fromPit)
        {
            if (fromPit) GameManager.Instance.ApplyDamage();
            transform.position = RespawnPoint;
            _rb.linearVelocity = Vector2.zero;
            _invincibility = 1f;
        }

        public Vector2 Velocity => _rb != null ? _rb.linearVelocity : Vector2.zero;
    }
}
