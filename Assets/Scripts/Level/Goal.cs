using UnityEngine;
using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Level
{
    public class Goal : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponent<PlayerController>();
            if (p == null) return;
            GameManager.Instance.Goal();
            AudioManager.Instance?.Play(Sfx.Goal);
        }
    }
}
