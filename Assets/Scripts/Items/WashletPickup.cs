using Unchikun.Core;
using Unchikun.Player;

namespace Unchikun.Items
{
    public class WashletPickup : Pickup
    {
        protected override void Start()
        {
            base.Start();
            Score = GameConfig.ScoreWashlet;
            var sr = GetComponent<UnityEngine.SpriteRenderer>();
            sr.sprite = SpriteFactory.Washlet();
        }

        protected override void OnCollect(PlayerController player)
        {
            GameManager.Instance.ApplyShield(GameConfig.WashletShield);
            AudioManager.Instance?.Play(Sfx.ShieldOn);
        }
    }
}
