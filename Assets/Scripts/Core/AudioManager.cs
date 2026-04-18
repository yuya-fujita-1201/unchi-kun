using UnityEngine;

namespace Unchikun.Core
{
    public enum Sfx
    {
        Jump,
        Land,
        Coin,
        Stomp,
        Damage,
        ShieldOn,
        ShieldBreak,
        Goal,
        Click,
    }

    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Play(Sfx sfx)
        {
            // Placeholder: AudioClips can be assigned later.
        }

        public void PlayBgm(string name)
        {
            // Placeholder for BGM playback.
        }

        public void StopBgm()
        {
        }
    }
}
