using UnityEngine;
using Unchikun.Core;

namespace Unchikun.Player
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerAnimator : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private Sprite[] _runFrames;
        private Sprite _idle, _jump, _hurt, _shield;
        private float _runT;
        private int _runIdx;
        private SpriteRenderer _shieldAura;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _idle = SpriteFactory.PlayerSprite(2);
            _runFrames = new[] { SpriteFactory.PlayerSprite(1), SpriteFactory.PlayerSprite(2) };
            _jump = SpriteFactory.PlayerSprite(1);
            _hurt = SpriteFactory.PlayerSprite(5);
            _shield = SpriteFactory.PlayerSprite(3);
            _sr.sprite = _idle;

            var aura = new GameObject("ShieldAura");
            aura.transform.SetParent(transform, false);
            _shieldAura = aura.AddComponent<SpriteRenderer>();
            _shieldAura.sprite = SpriteFactory.Shield();
            _shieldAura.sortingOrder = _sr.sortingOrder - 1;
            _shieldAura.enabled = false;
        }

        public void Tick(Vector2 velocity, bool grounded, int facing, bool invincible, bool shielded)
        {
            Sprite target;
            if (shielded) target = _shield;
            else if (!grounded) target = _jump;
            else if (Mathf.Abs(velocity.x) > 0.2f)
            {
                _runT += Time.deltaTime;
                if (_runT >= 0.13f) { _runT = 0f; _runIdx = (_runIdx + 1) % _runFrames.Length; }
                target = _runFrames[_runIdx];
            }
            else { target = _idle; }

            if (invincible && Time.frameCount % 8 < 4) target = _hurt;

            _sr.sprite = target;
            _sr.flipX = facing < 0;

            float sx = 1f, sy = 1f;
            if (!grounded)
            {
                if (velocity.y > 1f) { sx = 0.92f; sy = 1.08f; }
                else if (velocity.y < -1f) { sx = 1.05f; sy = 0.95f; }
            }
            transform.localScale = new Vector3(sx, sy, 1f);

            _shieldAura.enabled = shielded;
            if (shielded)
            {
                float scale = 1f + Mathf.Sin(Time.time * 4f) * 0.05f;
                _shieldAura.transform.localScale = Vector3.one * scale;
            }
        }
    }
}
